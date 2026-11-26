using System.Collections.Concurrent;
using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Services
{
    public class UserAccessService : IUserAccessService
    {
        private readonly OktaGroupConfig _oktaGroupConfig;
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        // In-memory store for pending requests. 
        // TODO: Move to DataProvider/DB for persistence across restarts.
        private static readonly ConcurrentDictionary<int, UserAccessRequest> _pendingRequests = new();
        private static int _nextId = 1;
        private static readonly object _idLock = new();

        public UserAccessService(OktaGroupConfig oktaGroupConfig, ILoggerFactory loggerFactory, IHttpClientFactory httpClientFactory)
        {
            _oktaGroupConfig = oktaGroupConfig;
            _logger = loggerFactory.CreateLogger<UserAccessService>();
            _httpClientFactory = httpClientFactory;
        }

        public Task<ResultObject> SubmitAccessRequest(string email)
        {
            var result = new ResultObject();
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    result.AddError("Email is required.");
                    return Task.FromResult(result);
                }

                email = email.Trim().ToLowerInvariant();

                if (!email.EndsWith("@halliburton.com", StringComparison.OrdinalIgnoreCase))
                {
                    result.AddError("Only @halliburton.com email addresses are allowed.");
                    return Task.FromResult(result);
                }

                // Check for duplicate pending request
                if (_pendingRequests.Values.Any(r => r.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && r.Status == "Pending"))
                {
                    result.AddError("An access request for this email is already pending.");
                    return Task.FromResult(result);
                }

                int id;
                lock (_idLock)
                {
                    id = _nextId++;
                }

                var request = new UserAccessRequest
                {
                    Id = id,
                    Email = email,
                    RequestedAt = DateTime.UtcNow,
                    Status = "Pending"
                };

                _pendingRequests.TryAdd(id, request);
                _logger.LogInformation($"Access request submitted for {email} (ID: {id})");
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Error submitting access request");
                result.AddException(ex);
            }
            return Task.FromResult(result);
        }

        public ResultObject<List<UserAccessRequest>> GetPendingRequests()
        {
            var result = new ResultObject<List<UserAccessRequest>>();
            try
            {
                result.Data = _pendingRequests.Values
                    .Where(r => r.Status == "Pending")
                    .OrderByDescending(r => r.RequestedAt)
                    .ToList();
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Error getting pending requests");
                result.AddException(ex);
            }
            return result;
        }

        public async Task<ResultObject> ApproveRequest(int requestId)
        {
            var result = new ResultObject();
            try
            {
                if (!_pendingRequests.TryGetValue(requestId, out var request))
                {
                    result.AddError("Request not found.");
                    return result;
                }

                if (request.Status != "Pending")
                {
                    result.AddError("Request has already been processed.");
                    return result;
                }

                // Add user to Okta internal group
                var addResult = await AddUserToOktaGroup(request.Email);
                if (!addResult.Success)
                {
                    result.AddResult(addResult);
                    return result;
                }

                request.Status = "Approved";
                _logger.LogInformation($"Access request approved for {request.Email} (ID: {requestId})");
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Error approving request {requestId}");
                result.AddException(ex);
            }
            return result;
        }

        public ResultObject RejectRequest(int requestId)
        {
            var result = new ResultObject();
            try
            {
                if (!_pendingRequests.TryGetValue(requestId, out var request))
                {
                    result.AddError("Request not found.");
                    return result;
                }

                request.Status = "Rejected";
                _pendingRequests.TryRemove(requestId, out _);
                _logger.LogInformation($"Access request rejected for {request.Email} (ID: {requestId})");
                result.Success = true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Error rejecting request {requestId}");
                result.AddException(ex);
            }
            return result;
        }

        public async Task<ResultObject> AddInternalUser(string email)
        {
            var result = new ResultObject();
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    result.AddError("Email is required.");
                    return result;
                }

                email = email.Trim();

                if (!email.EndsWith("@halliburton.com", StringComparison.OrdinalIgnoreCase))
                {
                    result.AddError("Only @halliburton.com email addresses are allowed.");
                    return result;
                }

                result = await AddUserToOktaGroup(email);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, $"Error adding internal user {email}");
                result.AddException(ex);
            }
            return result;
        }

        /// <summary>
        /// Looks up a user by email in Okta, then adds them to the MxS internal users group.
        /// Uses two Okta API calls:
        /// 1. GET /api/v1/users?q={email} — get user details
        /// 2. PUT /api/v1/groups/{groupId}/users/{userId} — add to group
        /// </summary>
        private async Task<ResultObject> AddUserToOktaGroup(string email)
        {
            var result = new ResultObject();
            var client = _httpClientFactory.CreateClient();

            // Step 1: Look up user by email
            var userLookupUrl = $"{_oktaGroupConfig.BaseUrl}users?q={Uri.EscapeDataString(email)}";
            var lookupRequest = new HttpRequestMessage(HttpMethod.Get, userLookupUrl);
            lookupRequest.Headers.Authorization = new AuthenticationHeaderValue("SSWS", _oktaGroupConfig.StaticToken);

            _logger.LogInformation($"Looking up Okta user by email: {email}");
            var lookupResponse = await client.SendAsync(lookupRequest);

            if (!lookupResponse.IsSuccessStatusCode)
            {
                var errorBody = await lookupResponse.Content.ReadAsStringAsync();
                _logger.LogCritical($"Okta user lookup failed for {email}. Status: {lookupResponse.StatusCode}. Response: {errorBody}");
                result.AddError($"Failed to look up user in Okta. Status: {lookupResponse.StatusCode}");
                return result;
            }

            var lookupBody = await lookupResponse.Content.ReadAsStringAsync();
            var users = JArray.Parse(lookupBody);

            if (users.Count == 0)
            {
                result.AddError($"User '{email}' was not found in Okta. Please verify the email address.");
                return result;
            }

            // Find exact email match from results
            var matchedUser = users.FirstOrDefault(u =>
                string.Equals(u["profile"]?["email"]?.ToString(), email, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(u["profile"]?["login"]?.ToString(), email, StringComparison.OrdinalIgnoreCase));

            if (matchedUser == null)
            {
                result.AddError($"No exact match found for '{email}' in Okta.");
                return result;
            }

            var userId = matchedUser["id"]?.ToString();
            if (string.IsNullOrEmpty(userId))
            {
                result.AddError("Could not extract user ID from Okta response.");
                return result;
            }

            _logger.LogInformation($"Found Okta user: {userId} for email: {email}");

            // Step 2: Add user to the internal group
            var groupId = _oktaGroupConfig.InternalGroupId;
            if (string.IsNullOrEmpty(groupId))
            {
                result.AddError("Internal group ID is not configured. Check OktaGroupConfig:InternalGroupId in appsettings.");
                return result;
            }

            var addToGroupUrl = $"{_oktaGroupConfig.BaseUrl}groups/{groupId}/users/{userId}";
            var addRequest = new HttpRequestMessage(HttpMethod.Put, addToGroupUrl);
            addRequest.Headers.Authorization = new AuthenticationHeaderValue("SSWS", _oktaGroupConfig.StaticToken);

            _logger.LogInformation($"Adding user {userId} to Okta group {groupId}");
            var addResponse = await client.SendAsync(addRequest);

            if (!addResponse.IsSuccessStatusCode)
            {
                var errorBody = await addResponse.Content.ReadAsStringAsync();
                _logger.LogCritical($"Failed to add user {userId} to group {groupId}. Status: {addResponse.StatusCode}. Response: {errorBody}");
                result.AddError($"Failed to add user to Okta group. Status: {addResponse.StatusCode}");
                return result;
            }

            _logger.LogInformation($"Successfully added user {email} ({userId}) to internal group {groupId}");
            result.Success = true;
            return result;
        }
    }
}
