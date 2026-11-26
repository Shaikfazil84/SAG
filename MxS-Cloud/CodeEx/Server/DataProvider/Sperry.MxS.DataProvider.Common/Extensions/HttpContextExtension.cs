using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Extensions
{
    public static class HttpContextExtension
    {
        public static MxSUser GetMxSUser(this HttpContext context)
        {
            object mxsUserObj = context.Items["MxSUser"];
            if (mxsUserObj != null)
            {
                return (MxSUser)mxsUserObj;
            }
            return null;
        }
    }
}
