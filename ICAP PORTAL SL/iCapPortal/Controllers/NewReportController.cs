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

    public class NewReportController : Controller
    {
        // GET: NewReport
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IReportRepository _repo;
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult NewReport()
        {
            return View(_repo.MeterReadingReports());
        }

        public JsonResult MeterReadingsPosted()
        {
            return Json(_repo.MeterReadingReports(), JsonRequestBehavior.AllowGet);
        }
    }
}