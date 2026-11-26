using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.ObservatoryService.Common.Interface.Services;

namespace Sperry.MxS.ObservatoryService.Services
{
    public class MxSAppUserService : IMxSAppUserService
    {
        private readonly IMxSAppUserRepository _appUserRepository;
        private readonly IMxSResourceGroupRepository _resourceGroupRepository;

        public MxSAppUserService(IMxSAppUserRepository appUserRepository, IMxSResourceGroupRepository resourceGroupRepository)
        {
            _appUserRepository = appUserRepository;
            _resourceGroupRepository = resourceGroupRepository;

        }
        public ResultObject<List<AppUser>> GetAppUsersMappedToWell(Guid wellId)
        {
            ResultObject<List<AppUser>> result = new ResultObject<List<AppUser>>();
            List<ResourceGroup> resources = GetResourcesByWell(wellId);
            if (resources != null || !resources.Any())
            {
                List<AppUser> internalAppUsers = _appUserRepository.GetAppUser(MxSUserType.Internal);

                List<AppUser> appUsersMappedtoWell = resources.Select(r => r.AppUser).ToList();

                appUsersMappedtoWell.RemoveAll(x => internalAppUsers.Exists(a => a.Id == x.Id));

                result.Data = appUsersMappedtoWell;
            }
            else
            {
                result.Success = true;
                string message = $"No well resource found";
                result.AddMessage(message);
                result.Success = false;

            }
            return result;
        }
        private List<ResourceGroup> GetResourcesByWell(Guid wellId)
        {
            List<ResourceGroup> resource = _resourceGroupRepository.GetResourcesByWell(wellId).ToList();
            return resource;
        }
    }
}
