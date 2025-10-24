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
    [SessionCheck]
    public class QrCodePrintingController : Controller
    {
        // GET: QrCodePrinting
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IQrCodePrintingRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public QrCodePrintingController(IQrCodePrintingRepository qrrepo, IDataHelperRepository datarepo)
        {
            _repo = qrrepo;
            _datarepo = datarepo;
        }
        public ActionResult Index()
        {
            return View(_repo.GetBPs());
        }
        public JsonResult Printx(QrCodePrintingViewModel model,  string Printer)
        {
            return Json(_repo.Printx(model, Printer));
        }
        public JsonResult PrintWarehouse(QrCodePrintingViewModel model, string Printer)
        {
            return Json(_repo.PrintWarehouse(model));
        }

        public FileResult GetReportBp()
        {
            string ReportURL = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Crystal Report/") + "QRCode1.pdf");
            byte[] FileBytes = System.IO.File.ReadAllBytes(ReportURL);
            return File(FileBytes, "application/pdf");
        }
        public FileResult GetReportWarehouse()
        {
            string ReportURL = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Crystal Report/") + "QRCode1 - Warehouse.pdf");
            byte[] FileBytes = System.IO.File.ReadAllBytes(ReportURL);
            return File(FileBytes, "application/pdf");
        }
    }
}