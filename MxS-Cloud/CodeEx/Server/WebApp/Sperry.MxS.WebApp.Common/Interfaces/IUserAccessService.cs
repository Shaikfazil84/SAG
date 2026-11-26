using Sperry.MxS.Core.Common.Models.Okta;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IUserAccessService
    {
        Task<ResultObject> SubmitAccessRequest(string email);
        ResultObject<List<UserAccessRequest>> GetPendingRequests();
        Task<ResultObject> ApproveRequest(int requestId);
        ResultObject RejectRequest(int requestId);
        Task<ResultObject> AddInternalUser(string email);
    }
}
