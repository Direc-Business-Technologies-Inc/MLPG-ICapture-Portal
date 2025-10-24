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

    public class TenantFormController : Controller
    {
        // GET: TenantForm
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly ITenantFormRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public TenantFormController(ITenantFormRepository tlrepo, IDataHelperRepository datarepo)
        {
            _repo = tlrepo;
            _datarepo = datarepo;
        }


        public ActionResult Index()
        {
            //return View();
            return View(_repo.GetFiles());
        }


        [HttpPost]
        public ActionResult PostFormModel(TenantFormViewModel viewmodel1)
        {
            string InputFileName = "";
            if (ModelState.IsValid)
            {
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
            }
            return RedirectToAction("Index");
            //return Json(_repo.PostFormModel(viewModel1, InputFileName));
        }



        public JsonResult DeleteUploadedForm(int id)
        {
            //return View();
            return Json(_repo.DeleteUploadedForm(id));
        }

        public JsonResult DownloadForm(string fileName)
        {
            string downloadPath = Path.Combine(Server.MapPath("~/UploadedFiles/") + fileName);
            //return View();
            return Json(_repo.DownloadForm(downloadPath, fileName));
        }
        

        public FileResult DownloadFormFileResult(string fileName)
        {

            byte[] fileBytes = System.IO.File.ReadAllBytes(Path.Combine(Server.MapPath("~/UploadedFiles/") + fileName));
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }

    }
}