using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace iCapPortal.Helpers
{
    public class RoleChecker : System.Web.Mvc.ActionFilterAttribute
    {
        public string Role { get; set; }
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //HttpSessionStateBase session = filterContext.HttpContext.Session;
            var session = System.Web.HttpContext.Current.Session;
            //var test = session["iCAPUserType"].ToString();
            if (session["iCAPUserType"].ToString() != Role)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary {
                                { "Controller", "Home" },
                                { "Action", "Index" }
                    });
            }
        }

    }
}