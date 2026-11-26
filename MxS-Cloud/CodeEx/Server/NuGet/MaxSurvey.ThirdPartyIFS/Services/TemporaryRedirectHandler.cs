using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MaxSurvey.ThirdPartyIFS.Services
{
    public class TemporaryRedirectHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode == HttpStatusCode.Found)
            {
                Uri location = response.Headers.Location;
                if (location == null)
                {
                    return response;
                }

                using (HttpRequestMessage clone = await CloneRequest(request, location))
                {
                    response = await base.SendAsync(clone, cancellationToken);
                }
            }
            return response;
        }

        private async Task<HttpRequestMessage> CloneRequest(HttpRequestMessage request, Uri location)
        {
            HttpRequestMessage clone = new HttpRequestMessage(request.Method, location);

            if (request.Content != null)
            {
                clone.Content = await CloneContent(request);
                if (request.Content.Headers != null)
                {
                    CloneHeaders(clone, request);
                }
            }

            clone.Version = request.Version;
            CloneProperties(clone, request);
            CloneKeyValuePairs(clone, request);
            return clone;
        }

        private async Task<StreamContent> CloneContent(HttpRequestMessage request)
        {
            MemoryStream memstrm = new MemoryStream();
            await request.Content.CopyToAsync(memstrm).ConfigureAwait(false);
            memstrm.Position = 0;
            return new StreamContent(memstrm);
        }

        private void CloneHeaders(HttpRequestMessage clone, HttpRequestMessage request)
        {
            foreach (KeyValuePair<string, IEnumerable<string>> header in request.Content.Headers)
            {
                clone.Content.Headers.Add(header.Key, header.Value);
            }
        }

        private void CloneProperties(HttpRequestMessage clone, HttpRequestMessage request)
        {
            foreach (KeyValuePair<string, object> prop in request.Properties)
            {
                clone.Properties.Add(prop);
            }
        }

        private void CloneKeyValuePairs(HttpRequestMessage clone, HttpRequestMessage request)
        {
            foreach (KeyValuePair<string, IEnumerable<string>> header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }
        }
    }
}
