using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace iCapPortal.Helpers
{
    public class SessionCheck : System.Web.Mvc.ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = System.Web.HttpContext.Current.Session;
            //HttpSessionStateBase session = filterContext.HttpContext.Session;
            if (session["Username"] == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary {
                                { "Controller", "Account" },
                                { "Action", "Login" }
                    });
            }
        }
    }
}