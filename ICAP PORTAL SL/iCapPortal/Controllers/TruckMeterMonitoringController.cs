
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    public class TruckMeterMonitoringController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly ITruckMeterMonitoringRepository _repo;

        public TruckMeterMonitoringController(ITruckMeterMonitoringRepository repo)
        {
            _repo = repo;
        }
        // GET: TruckMeterMonitoring
        public ActionResult Index()
        {
            return View(_repo.GetTankLogs());
        }
    }
}