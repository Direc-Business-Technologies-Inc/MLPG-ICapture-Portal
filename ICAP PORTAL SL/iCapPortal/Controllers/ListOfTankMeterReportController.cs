using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class ListOfTankMeterReportController : Controller
    {
        // GET: ListOfTankMeterReport
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        // GET: NewReport
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IReportRepository _repo;
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult ListOfTankMeterReport()
        {
            try
            {
                ReportViewModel model = new ReportViewModel();

                model.MeterReadingReportss = sql.GetData(query.GetTankMeterReadingReport(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
                {
                    Store = x["Store"].ToString(),
                    Tenant = x["Tenant"].ToString(),
                    WhsCode = x["WarehouseCode"].ToString(),
                    TankMeterSerial = x["TankMeterSerial"].ToString(),
                    Personnel = x["AssignedTechnician"].ToString(),
                    Schedule_Day = x["Schedule_Day"].ToString(),
                    TankLevelReadDate = x["TankLevelReadDate"].ToString(),
                    Reading = x["Reading"].ToString(),
                    Remarks = x["Remarks"].ToString(),
                }).OrderByDescending(x => x.Id).ToList();

                return View(model);
            }
            catch (Exception ex)
            {

                return View(ex);
            }
        }

    }
}