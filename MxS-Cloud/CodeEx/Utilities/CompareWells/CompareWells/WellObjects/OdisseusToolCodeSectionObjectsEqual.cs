using Sperry.MxS.Core.Common.Models.Odisseus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Infrastructure.ModelsCompare
{
    public class OdisseusToolCodeSectionObjectsEqual
    {
        public static bool IsEqual(OdisseusToolCodeSection newToolCode, OdisseusToolCodeSection oldToolCode)
        {
            if (newToolCode.Id.Equals(oldToolCode.Id)
                && newToolCode.WellId.Equals(oldToolCode.WellId)
                && newToolCode.OdisseusToolCodeParamsId.Equals(oldToolCode.OdisseusToolCodeParamsId)
                && (newToolCode.Customer ?? "").Equals(oldToolCode.Customer ?? "")
                && Math.Abs((newToolCode.StartDepth) - (oldToolCode.StartDepth)) <= 0.00001
                && Math.Abs((newToolCode.EndDepth) - (oldToolCode.EndDepth)) <= 0.00001
                && (newToolCode.ToolCodeName ?? "").Equals(oldToolCode.ToolCodeName ?? "")
                && newToolCode.IsStartDepthValid == oldToolCode.IsStartDepthValid
                && newToolCode.IsEndDepthValid == oldToolCode.IsEndDepthValid
                && newToolCode.ShowEnd == oldToolCode.ShowEnd
                && newToolCode.IsEndDepthEnabled == oldToolCode.IsEndDepthEnabled
                //&& (newToolCode.LastEditedBy ?? "").Equals(oldToolCode.LastEditedBy ?? "")
                //&& (newToolCode.CreatedBy ?? "").Equals(oldToolCode.CreatedBy ?? "")
                //&& DateTime.Equals(newToolCode.LastEditedTime, oldToolCode.LastEditedTime)
                //&& DateTime.Equals(newToolCode.CreatedTime, oldToolCode.CreatedTime)
                )
            {
                return true;
            }
            return false;
        }
    }
}
