using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace iCapPortal.Controllers.API
{
    public class MobileController : ApiController
    {
        [HttpPost]
        [Route("Api/Mobile/Login")]
        public string Login()
        {
            return "";
        }
    }
}
