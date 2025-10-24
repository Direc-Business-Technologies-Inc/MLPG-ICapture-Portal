using DomainLayer.ViewModels;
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
    public class ReportsController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IReportRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public ReportsController(IReportRepository repo, IDataHelperRepository datarepo)
        {
            _repo = repo;
            _datarepo = datarepo;
        }
        // GET: Reports
        public ActionResult Index()
        {
            return View(_repo.GetData());
        }
        public JsonResult FindWIthDate(string DateRange)
        {
            return Json(_repo.GetLogsWithDateRange(DateRange));
        }
        public JsonResult Export(ReportViewModel model)
        {
            return Json(_repo.Export(model));
        }
        public JsonResult NewExport(ReportViewModel model, string DateRange)
        {
            var path = db.Settings.Where(x => x.Title == "Reports").Select(x => x.Value).FirstOrDefault();
            var directory = new DirectoryInfo(Server.MapPath(path));

            if (directory.Exists == false)
            {
                directory.Create();
            }
            return Json(_repo.NewExport(model, DateRange, Server.MapPath(path)));
        }
        public JsonResult Export2(ReportViewModel model)
        {
            return Json(_repo.Export2(model));
        }

        public JsonResult NewExportReport2(ReportViewModel model, string DateRange)
        {
            return Json(_repo.NewExportReport2(model, DateRange));
        }


        public JsonResult NewExportReport3(ReportViewModel model, string DateRange)
        {
            return Json(_repo.NewExportReport3(model, DateRange));
        }

        public ActionResult DownloadFile(string FileName)
        {
            string filename = FileName;
            var path = db.Settings.Where(x => x.Title == "Reports").Select(x => x.Value).FirstOrDefault();
            var directory = new DirectoryInfo(Server.MapPath(path));

            if (directory.Exists == false)
            {
                directory.Create();
            }
            string filepath = Path.Combine(Server.MapPath(path) + FileName);
            byte[] filedata = System.IO.File.ReadAllBytes(filepath);
            string contentType = MimeMapping.GetMimeMapping(filepath);

            var cd = new System.Net.Mime.ContentDisposition
            {
                FileName = filename,
                Inline = false,
            };

            Response.AppendHeader("Content-Disposition", cd.ToString());

            return File(filedata, contentType, FileName);
        }
    }
}