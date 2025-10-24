
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class TankLevelMonitoringController : Controller
    {
        // GET: TankLevelMonitoring

        ApplicationDbContext db = new ApplicationDbContext();
        private readonly ITankLevelMonitoringRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public TankLevelMonitoringController(ITankLevelMonitoringRepository tlrepo, IDataHelperRepository datarepo)
        {
            _repo = tlrepo;
            _datarepo = datarepo;
        }
        public ActionResult Index()
        {
            //return View(_repo.GetLogs());
            return View(_repo.GetTankLogs());
        }
    }
}