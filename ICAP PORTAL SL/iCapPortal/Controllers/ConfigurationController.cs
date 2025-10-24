using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class ConfigurationController : Controller
    {
        // GET: Configuration

        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IConfigurationRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public ConfigurationController(IConfigurationRepository cfrepo, IDataHelperRepository datarepo)
        {
            _repo = cfrepo;
            _datarepo = datarepo;
        }
        public ActionResult Index()
        {
            //ConfigurationViewModel viewModel = _service.GetSettings();
            //return View(viewModel);
            
            return View();
        }

        public JsonResult SaveSettings(ConfigurationViewModel.ConnectionSetting model)
        {
            return Json(_repo.SaveSettings(model));

        }
        public JsonResult GetSetting()
        {
            return Json(_repo.GetSetting());

        }
        //public JsonResult GetCompanies(ConfigurationViewModel viewModel)
        //{
        //    var companies = _service.GetCompanies(viewModel);
        //    return Json(companies);
        //}


        //public JsonResult SaveConfiguration(ConfigurationViewModel viewModel)
        //{

        //    try
        //    {
        //        _service.SaveConfig(viewModel);
        //        return Json("Successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json($"error: {ex.Message}");
        //    }
        //}
    }
}