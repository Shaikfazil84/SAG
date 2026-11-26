using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.ObservatoryService.Common.Extensions
{
    public static class ExceptionExtension
    {
        public static string FormatException(this Exception ex)
        {
            var stackTrace = ex.StackTrace;
            string message = ex.Message;
            while ((ex = ex.InnerException) != null)
            {
                message = string.Format("{0}\n    {1}", message, ex.Message);
            }
            return string.Format("{0}\n    {1}", message, stackTrace); ;
        }
    }
}
