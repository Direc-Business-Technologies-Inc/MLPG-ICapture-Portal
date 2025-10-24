using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck()]
    [RoleChecker(Role = "Admin")]
    public class TankReconcileController : Controller
    {
        // GET: TankReconcile
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly ITankReconcileRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public TankReconcileController(ITankReconcileRepository tlrepo, IDataHelperRepository datarepo)
        {
            _repo = tlrepo;
            _datarepo = datarepo;
        }

        public ActionResult Index()
        {
            //return View();
            return View(_repo.Index());
        }

        public JsonResult GetLogsWithDateRange(string DateRange)
        {
            return Json(_repo.GetLogsWithDateRange(DateRange));
        }


        public JsonResult PostInventoryCount(TankReconcileViewModel model)
        {
            return Json(_repo.PostInventoryCount(model));
        }

    }
}