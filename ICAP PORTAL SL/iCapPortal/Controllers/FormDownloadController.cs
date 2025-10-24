
using iCapPortal.Helpers;
using InfrastructureLayer.Repositories;
using System.IO;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck()]
    [RoleChecker(Role = "Tenant")]
    public class FormDownloadController : Controller
    {
        // GET: FormDownload
        private readonly ITenantFormRepository _repo;

        public FormDownloadController(ITenantFormRepository repo)
        {
            _repo = repo;
        }

        public ActionResult Index()
        {
            return View(_repo.GetFiles());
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