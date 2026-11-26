using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Sperry.MxS.CoordSys.Server.Controllers
{
   
    public class ControllerBase : Controller
    {
        protected string GetAccessToken(HttpRequest httpRequest)
        {
            try
            {
                return Request.Headers["Authorization"].ToString().Split(' ')[1];
            }
            catch { }
            return null;
        }
    }
}
