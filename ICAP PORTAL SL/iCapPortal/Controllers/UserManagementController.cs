using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class UserManagementController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IUserManagementRepository _uarepo;
        private readonly IDataHelperRepository _datarepo;
        private ApplicationUserManager _userManager;

        public UserManagementController(IUserManagementRepository itrrepo, IDataHelperRepository datarepo)
        {
            _uarepo = itrrepo;
            _datarepo = datarepo;
        }
        public ApplicationUserManager UserManager
        {
            get
            {
                var xx = _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
                return xx;
            }
            private set
            {
                _userManager = value;
            }
        }
        // GET: UserManagement
        public ActionResult Index()
        {
            return View(_uarepo.GetUserAccounts());
        }
        public JsonResult FindUser(int userID)
        {
            return Json(_uarepo.GetUserAccountDetails(userID));
        }

        [HttpPost]
        public JsonResult AddUserAccount(UserManagementViewModel.UserAccount model)
        {
            return Json(_uarepo.AddUserAccount(model));
        }
        
        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }
        public JsonResult UpdateUserAccount(UserManagementViewModel.UserAccount model)
        {
            return Json(_uarepo.UpdateUserAccount(model));
        }
    }
}