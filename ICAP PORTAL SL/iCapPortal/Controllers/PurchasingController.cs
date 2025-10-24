using iCapPortal.Helpers;
using iCapPortal.Models;
using iCapPortal.Helpers;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class PurchasingController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IMeterReadingRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        // GET: Purchasing

        public PurchasingController(IMeterReadingRepository mrrepo, IDataHelperRepository datarepo)
        {
            _repo = mrrepo;
            _datarepo = datarepo;
        }
        public ActionResult Index()
        {
            return View();
        }
    }
}