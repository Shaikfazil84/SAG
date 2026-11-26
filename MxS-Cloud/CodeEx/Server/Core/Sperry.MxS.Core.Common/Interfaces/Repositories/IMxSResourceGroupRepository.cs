using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSResourceGroupRepository
    {
        List<ResourceGroup> GetResourcesByWell(Guid wellId);

        List<ResourceGroup> GetResourcesAppUser(Guid wellId, Guid userId, MxSSecurityPermission permission);

        List<ResourceGroup> GetResourcesByUser(Guid appUserId);

        bool DeleteResource(ResourceGroup? resourcegroup);

        bool AddResource(ResourceGroup? resourcegroup);

        List<ResourceGroup> GetResourceGroup(Guid wellId, MxSSecurityPermission permission);
    }

}
