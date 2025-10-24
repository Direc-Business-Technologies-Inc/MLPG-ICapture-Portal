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
    public class PaymentController : Controller
    {
        // GET: Payment
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IPaymentRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public PaymentController(IPaymentRepository tlrepo, IDataHelperRepository datarepo)
        {
            _repo = tlrepo;
            _datarepo = datarepo;
        }


        public ActionResult Index(string year)
        {
            List<int> Years = new List<int>();
            DateTime startYear = Convert.ToDateTime("01-01-2020");
            while (startYear.Year <= DateTime.Now.AddYears(30).Year)
            {
                Years.Add(startYear.Year);
                startYear = startYear.AddYears(1);
            }
            ViewBag.Years = Years;

            string getYearNow = (DateTime.Now).Year.ToString();

            return View(_repo.Index(getYearNow));
        }


        public JsonResult YearFilter(string year)
        {
            return Json(_repo.YearFilter(year));
        }




        [HttpPost]
        public ActionResult PostFormModel(PaymentViewModel viewmodel1)
        {
            string InputFileName = "";
            foreach (HttpPostedFileBase file in viewmodel1.UploadedFile)
            {
                InputFileName = Path.GetFileName(file.FileName);
                var filePath = Path.Combine(Server.MapPath("~/UploadedFiles/"));
                var extractedPath = Path.Combine(Server.MapPath("~/ExtractedFiles/"));
                var ServerSavePath = Path.Combine(Server.MapPath("~/UploadedFiles/") + InputFileName);
                _repo.Upload(file, filePath, ServerSavePath, extractedPath, InputFileName, viewmodel1);
                //assigning file uploaded status to ViewBag for showing message to user.  
                //ViewBag.UploadStatus = viewModel1.fileViewModel.files.Count().ToString() + " file(s) uploaded successfully.";
            }
            return RedirectToAction("Index");
        }







    }
}