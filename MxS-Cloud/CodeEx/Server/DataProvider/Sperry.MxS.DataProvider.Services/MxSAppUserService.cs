using System.Diagnostics;
using Sperry.MxS.DataProvider.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using System.Security.Permissions;
using Sperry.MxS.Core.Common.Models;
using System.Security;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSAppUserService : IMxSAppUserService
    {
        private readonly IMxSAppUserRepository _appUserRepository;
        private readonly IMxSResourceGroupRepository _resourceGroupRepository;
        private readonly IMxSAdminUserRepository _adminUserRepository;
        private readonly IMxsMxSAuthUserRepository _mxsAuthUserRepository;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        private readonly IMxSWellRepository _wellRepository;

        public MxSAppUserService(IMxSAppUserRepository appUserRepository,
                                    IMxSResourceGroupRepository resourceGroupRepository,
                                    IMxSAdminUserRepository adminUserRepository,
                                    IMxsMxSAuthUserRepository mxsAuthUserRepository,
                                    IMxSClientRealtimeservice clientRealtimeservice,
                                    IMxSWellRepository wellRepository)
        {
            _wellRepository = wellRepository;
            _appUserRepository = appUserRepository;
            _adminUserRepository = adminUserRepository;
            _mxsAuthUserRepository = mxsAuthUserRepository;
            _clientRealtimeservice = clientRealtimeservice;
            _resourceGroupRepository = resourceGroupRepository;
        }

        public ResultObject<AppUser> GetAppUser(Guid userId)
        {
            ResultObject<AppUser> result = new ResultObject<AppUser>();
            AppUser user = _appUserRepository.GetAppUser(userId);
            if (user != null)
            {
                result.Data = user;
            }
            else
            {
                string message = $"No user found for {userId}";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject<AppUser> GetAppUser(MxSUser loggedInUser)
        {
            ResultObject<AppUser> result = new ResultObject<AppUser>();
            AppUser user = _appUserRepository.GetAppUser(loggedInUser);
            if (user != null)
            {
                result.Data = user;
            }
            else
            {
                string message = $"No user found for {loggedInUser.Email}";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject AddAppUser(AppUser appUser)
        {
            ResultObject result = new ResultObject();
            bool flag = _appUserRepository.AddAppUser(appUser);
            if (flag)
            {
                return result;
            }
            else
            {
                string message = $"Error on adding app user with email: {appUser.Email}";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<List<AppUser>> GetAll3MWDUsers()
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            List<AppUser> users = _appUserRepository.GetAll3MWDUsers();
            if (users.Count != 0)
            {
                result.Data = users;
            }
            else
            {
                string message = $"3MWDUsers are not found";
                result.AddError(message);
            }

            return result;
        }

        public ResultObject<List<AppUser>> GetUsersByActiveStatus(bool isActive, Guid wellid)
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            ResultObject<List<AppUser>> users = GetAppUserDetails(isActive);
            ResultObject<List<AppUser>> resultObject = GetAppUsersMappedToWell(wellid);
            if (resultObject.Success && isActive)
            {
                List<AppUser> mappedUsers = resultObject.Data.ToList();
                users.Data.RemoveAll(x => mappedUsers.Exists(a => a.Id == x.Id));
            }
            result.Data = users.Data;
            result.Success = true;
            return result;
        }

        public ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId)
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            List<ResourceGroup> resources = GetResourcesByWell(wellId).ToList();
            if (resources == null || !resources.Any())
            {
                result.AddMessage("No well resource found");
                result.Data = null;
                result.Success = false;
            }
            else
            {
                List<AppUser> internalAppUsers = _appUserRepository.GetAppUser(MxSUserType.Internal);
                List<AppUser> appUsersMappedtoWell = resources.Select(r => r.AppUser).ToList();
                appUsersMappedtoWell.RemoveAll(x => internalAppUsers.Exists(a => a.Id == x.Id));
                result.Data = appUsersMappedtoWell;
                result.Success = true;
            }
            return result;
        }

        public ResultObject<bool> UpdateUsersStatus(List<Guid> userIds, bool isActive)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            foreach (var userId in userIds)
            {
                ResultObject<AppUser> user = GetAppUser(userId);
                if (user != null)
                {
                    _appUserRepository.UpdateUsersStatus(userId, isActive);
                    result.Success = true;
                    result.Data = true;
                }
                else
                {
                    string message = $"No user found for {userId}";
                    result.AddError(message);
                    result.Success = true;
                }
            }
            return result;
        }

        public ResultObject<Guid> GetWellMappedFor3MWDUser(Guid userId)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            ResourceGroup resourceUser = GetResourcesByUser(userId).FirstOrDefault();
            if (resourceUser != null)
            {
                result.Data = resourceUser.WellId;
            }
            else
            {
                string message = $"No well found";
                result.AddError(message);
                result.Data = Guid.Empty;
            }
            return result;
        }

        public ResultObject<List<Guid>> GetAllWellsMappedFor3MWDUser(Guid userId)
        {
            ResultObject<List<Guid>> result = new ResultObject<List<Guid>>();
            List<Guid> resourceUsers = GetResourcesByUser(userId).Select(w => w.WellId).ToList();
            if (resourceUsers.Count != 0)
            {
                result.Data = resourceUsers;
            }
            else
            {
                string message = $"No well found";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<List<AdminUser>> GetAllAdminUsers()
        {
            ResultObject<List<AdminUser>> result = new ResultObject<List<AdminUser>>();
            List<AdminUser> adminUsers = _adminUserRepository.GetAllAdminUsers();
            if (adminUsers != null || adminUsers.Any())
            {
                result.Data = adminUsers;
                result.Success = true;
            }
            else
            {
                string message = $"No admin users found";
                result.AddError(message);
                result.Data = null;
            }
            return result;
        }

        public ResultObject<bool> AddAdminUser(AdminUser adminUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            List<AdminUser> user = _adminUserRepository.GetAdminUser(adminUser.EmailId);
            if (user != null && user.Any())
            {
                result.AddError("The user is already an admin");
                result.Success = false;
                result.Data = false;
            }
            else
            {
                _adminUserRepository.AddAdminUser(adminUser);
                result.Success = true;
                result.Data = true;
            }
            return result;
        }

        public ResultObject<bool> RemoveAdminUser(AdminUser adminUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            bool isAdmin = true;
           // adminUser.EmailId = adminUser.EmailId.ToLower();
            bool flag = _adminUserRepository.RemoveAdminUser(adminUser, ref isAdmin);
            if (flag)
            {
                result.Success = true;
                result.Data = true;
            }
            else
            {
                if (isAdmin)
                {
                    string message = $"The user cannot be deleted as he is a permanent admin";
                    result.AddError(message);
                    result.Data = false;
                }
                else
                {
                    string message = $"The user is not an admin";
                    result.AddError(message);
                    result.Data = false;
                }
            }
            return result;
        }

        public ResultObject AssociateWellFor3MWDUser(Guid wellId, string wellName, List<Guid> userIds, MxSUser loggedInUser)
        {

            ResultObject result = new ResultObject();
            List<ResultObject> associateResultObjects = new List<ResultObject>();
            {
                DeleteRemoved3MWDUsers(wellId, userIds, MxSSecurityPermission.SurveyUpload, loggedInUser);
                foreach (Guid userId in userIds)
                {
                    ResultObject associateResult = AssociateWellFor3MwdUser(wellId, wellName, userId, loggedInUser);
                    associateResultObjects.Add(associateResult);
                }
                Well well = _wellRepository.GetWellInfo(wellId);
                if (well != null)
                {
                    well.MappedAppUsers = GetAppUsersMappedToWell(wellId).Data;
                }
                BroadcastWellChanges(new List<Well>() { well },true);
                result.Success = associateResultObjects.All(x => x.Success);
                return result;

            }
        }

        public ResultObject<bool> IsAdmin(string emailid)
        {
            ResultObject<bool> result = new ResultObject<bool>();

            List<AdminUser> users = _adminUserRepository.GetAdminUser(emailid);
            if (users != null && users.Any())
            {
                result.Success = true;
                result.Data = true;
            }
            else
            {
                result.Success = true;
                result.Data = false;
            }

            return result;
        }

        public ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, string wellName, List<Guid> userIds, MxSUser loggedInUser, bool isBroadcast = true)
        {
            Stopwatch sw = Stopwatch.StartNew();
            ResultObject result = new ResultObject();
            List<ResultObject> deleteResultObjects = new List<ResultObject>();

            foreach (Guid userId in userIds)
            {
                ResultObject deleteResult = Delete3MwdAssociation(wellId, userId, MxSSecurityPermission.SurveyUpload, loggedInUser, isBroadcast);
                deleteResultObjects.Add(deleteResult);
            }
            result.Success = deleteResultObjects.All(x => x.Success);
            return result;
        }

        private ResultObject Delete3MwdAssociation(Guid wellId, Guid userId, MxSSecurityPermission permission, MxSUser loggedInUser, bool isBroadcast)
        {
            ResultObject result = new ResultObject();
            List<Guid> wellIdsForDeletedResources = new List<Guid>();
            if (loggedInUser == null)
            {
                result.AddMessage($"{nameof(loggedInUser)} is needed");
            }

            if (wellId == Guid.Empty)
            {
                result.AddMessage($"{nameof(wellId)} is not valid");
            }

            if (userId == Guid.Empty)
            {
                result.AddMessage($"{nameof(userId)} is not valid");
            }

            if (result.Message.Length > 0)
                return result;

            ResultObject<AppUser> appUser = GetAppUser(userId);
            if (appUser == null)
            {
                result.AddMessage($"{nameof(userId)} is not valid");
            }
            else
            {
                List<ResourceGroup> resourceGroups = _resourceGroupRepository.GetResourcesAppUser(wellId, userId, permission).ToList();
                if (resourceGroups.Any())
                {
                    foreach (var resourcegroup in resourceGroups)
                    {
                        _resourceGroupRepository.DeleteResource(resourcegroup);
                        wellIdsForDeletedResources.Add(resourcegroup.WellId);
                    }
                    result.Success = true;
                    Well well = _wellRepository.GetWellInfo(wellId);
                    if (well != null)
                    {
                        well.MappedAppUsers = GetAppUsersMappedToWell(wellId).Data;
                    }
                    BroadcastWellChanges(new List<Well>() { well }, false, isBroadcast);
                }
            }
            return result;
        }

        private ResultObject<List<AppUser>> GetAppUserDetails(bool isActive)
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            result.Data = _appUserRepository.GetAppUserDetails(isActive);
            if (result.Data.Count != 0)
            {
                return result;
            }
            string message = "User Details not found";
            result.AddMessage(message);
            return result;
        }

        private List<ResourceGroup> GetResourcesByUser(Guid appUserId)
        {
            return _resourceGroupRepository.GetResourcesByUser(appUserId);
        }

        private List<ResourceGroup> GetResourcesByWell(Guid wellId)
        {
            List<ResourceGroup> resource = _resourceGroupRepository.GetResourcesByWell(wellId).ToList();
            return resource;
        }

        private ResultObject AssociateWellFor3MwdUser(Guid wellId, string wellName, Guid userId, MxSUser loggedInUser)
        {
            ResultObject result = new ResultObject();

            if (loggedInUser == null)
            {
                result.AddMessage($"{nameof(loggedInUser)} is needed");
            }

            if (wellId == Guid.Empty)
            {
                result.AddMessage($"{nameof(wellId)} is not valid");
            }

            if (userId == Guid.Empty)
            {
                result.AddMessage($"{nameof(userId)} is not valid");
            }

            if (result.Message.Length > 0)
                return result;

            ResultObject<AppUser> appUser = GetAppUser(userId);
            if (appUser == null)
            {
                result.AddMessage($"{nameof(userId)} is not valid");
            }
            else
            {
                List<ResourceGroup> alreadyPresentedResourceGroup = _resourceGroupRepository.GetResourcesAppUser(wellId, userId, MxSSecurityPermission.SurveyUpload);
                if (alreadyPresentedResourceGroup.Count == 0)
                {
                    ResourceGroup resourceGroup = new ResourceGroup()
                    {
                        AppUserId = appUser.Data.Id,
                        WellId = wellId,
                        Permission = MxSSecurityPermission.SurveyUpload,
                        Name = $"Resource Group for {wellName}",
                    };
                    _resourceGroupRepository.AddResource(resourceGroup);
                }
                result.Success = true;
            }

            return result;
        }

        private void BroadcastWellChanges(List<Well> wells, bool isNotify, bool isBroadcast = true)
        {
            foreach (Well well in wells)
            {
                if(isBroadcast)
                _clientRealtimeservice.BroadcastWellOnlyUpdate(well, MxSSaveCallerEnum.Client);
                _clientRealtimeservice.BroadcastWell3MWDResourecUpdate(well.Id, isNotify == true ? MxS3MWDActionType.Added : MxS3MWDActionType.Removed);
            }
        }

        private void DeleteRemoved3MWDUsers(Guid wellId, List<Guid> userIds, MxSSecurityPermission permission, MxSUser loggedInUser)
        {
            List<ResourceGroup> resourceGroupsToDelete = _resourceGroupRepository.GetResourceGroup(wellId, permission);

            //TODO Sandeep Commented in old also
            //List<Guid> wellIdsForDeletedResources = new List<Guid>();

            foreach (var resourcegroup in resourceGroupsToDelete)
            {
                if (!userIds.Contains(resourcegroup.AppUserId))
                {
                    _resourceGroupRepository.DeleteResource(resourcegroup);
                    //TODO Sandeep Commented in old also
                    //wellIdsForDeletedResources.Add(resourcegroup.WellId);
                }
            }
            //TODO Sandeep Commented in old also
            //if (wellIdsForDeletedResources.Count > 0)
            //{
            //    _repository.Commit();
            //    BroadcastWellChanges(wellIdsForDeletedResources);
            //}
        }

        public ResultObject<List<MxSAuthUser>> GetAllMxSAuthUsers()
        {
            ResultObject<List<MxSAuthUser>> result = new ResultObject<List<MxSAuthUser>>();
            List<MxSAuthUser> mxsAuthUsers = _mxsAuthUserRepository.GetAllMxSAuthUsers();
            if (mxsAuthUsers != null && mxsAuthUsers.Any())
            {
                result.Data = mxsAuthUsers;
                result.Success = true;
            }
            else
            {
                string message = $"No MxSAuthUsers found";
                result.AddError(message);
                result.Data = null;
            }
            return result;
        }

        public ResultObject<bool> AddMxSAuthUser(MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            List<MxSAuthUser> user = _mxsAuthUserRepository.GetMxSAuthUser(mxsAuthUser.EmailId);
            if (user != null && user.Any())
            {
                result.AddError("The user is already a MxSAuthUser");
                result.Success = false;
                result.Data = false;
            }
            else
            {
                _mxsAuthUserRepository.AddMxSAuthUser(mxsAuthUser);
                result.Success = true;
                result.Data = true;
            }
            return result;
        }

        public ResultObject<bool> RemoveMxSAuthUser(MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            bool isAuthUser = true;
            bool flag = _mxsAuthUserRepository.RemoveMxSAuthUser(mxsAuthUser, ref isAuthUser);
            if (flag)
            {
                result.Success = true;
                result.Data = true;
            }
            else
            {
                if (isAuthUser)
                {
                    string message = $"The user cannot be deleted as he is not deletable";
                    result.AddError(message);
                    result.Data = false;
                }
                else
                {
                    string message = $"The user is not a MxSAuthUser";
                    result.AddError(message);
                    result.Data = false;
                }
            }
            return result;
        }

        public ResultObject<bool> UpdateMxSAuthUser(MxSAuthUser mxsAuthUser)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            bool flag = _mxsAuthUserRepository.UpdateMxSAuthUser(mxsAuthUser);
            if (flag)
            {
                result.Success = true;
                result.Data = true;
            }
            else
            {
                string message = $"Error updating MxSAuthUser with email: {mxsAuthUser.EmailId}";
                result.AddError(message);
                result.Data = false;
            }
            return result;
        }

        public ResultObject<MxSAuthUser> IsMxSAuthUser(string emailid)
        {
            ResultObject<MxSAuthUser> result = new ResultObject<MxSAuthUser>();

            List<MxSAuthUser> users = _mxsAuthUserRepository.GetMxSAuthUser(emailid);
            if (users != null && users.Any())
            {
                result.Success = true;
                result.Data = users.FirstOrDefault();
            }
            else
            {
                result.Success = true;
                result.Data = null;
            }

            return result;
        }

        public ResultObject<List<MxSAuthUser>> GetMxSAuthUsersByRole(MxSAuthRole role)
        {
            ResultObject<List<MxSAuthUser>> result = new ResultObject<List<MxSAuthUser>>();
            List<MxSAuthUser> mxsAuthUsers = _mxsAuthUserRepository.GetMxSAuthUsersByRole(role);
            if (mxsAuthUsers != null && mxsAuthUsers.Any())
            {
                result.Data = mxsAuthUsers;
                result.Success = true;
            }
            else
            {
                string message = $"No MxSAuthUsers found for role: {role}";
                result.AddError(message);
                result.Data = null;
            }
            return result;
        }
    }
}
