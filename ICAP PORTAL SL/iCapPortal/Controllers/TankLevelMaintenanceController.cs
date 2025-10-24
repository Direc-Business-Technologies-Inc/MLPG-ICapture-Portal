using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class TankLevelMaintenanceController : Controller
    {
        // GET: TankLevelMaintenance
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly ITankLevelMaintenanceRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public TankLevelMaintenanceController(ITankLevelMaintenanceRepository tlrepo, IDataHelperRepository datarepo)
        {
            _repo = tlrepo;
            _datarepo = datarepo;
        }
        public ActionResult Index()
        {
            return View(_repo.GetBPs());
        }
        
        public JsonResult UpdateLevel(TankLevelMaintenanceViewModel.BP model)
        {
            //UPDATE TO SAP
            //return Json(_repo.Update(model));

            //UPDATE TO ADDON DB
            return Json(_repo.UpdateLevelAddon(model));
        }
    }
}
