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
    public class ListOfMeterReadingController : Controller
    {
      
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

        public ActionResult ListOfMeterReading()
        {
            try
            {
                ReportViewModel model = new ReportViewModel();
               
                model.MeterReadingReportss = sql.GetData(query.GetMeterReadingInSOReportNew(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
                {
                    Store = x["Store"].ToString(),
                    Tenant = x["Tenant"].ToString(),
                    Pressure = x["PressureType"].ToString(),
                    BillingCode = x["BillingCode"].ToString(),
                    DocNum = x["DocNum"].ToString(),
                    UoM = x["UomCode"].ToString(),
                    ConvertionFactor = x["ConvertionFactor"].ToString(),
                    InventoryUom = x["InventoryUom"].ToString(),
                    BillingUom = x["BillingUom"].ToString(),
                    ScannedDate = x["GasMeterReadingDate"].ToString(),
                    U_Previous = x["U_Previous"].ToString(),
                    U_Present = x["U_Present"].ToString(),
                    U_Consumption = x["U_Consumption"].ToString(),
                    U_Method = x["U_Method"].ToString(),
                    Remarks = x["Remarks"].ToString(),
                }).OrderByDescending(x => x.Id).ToList();

                return View(model);
            }
            catch (Exception ex)
            {

                return View(ex);
            }
          
        }

        public JsonResult MeterReadings()
        {
            ReportViewModel model = new ReportViewModel();

            model.MeterReadingReportss = sql.GetData(query.GetMeterReadingInSOReportNew(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
            {
                Store = x["Store"].ToString(),
                Tenant = x["Tenant"].ToString(),
                Pressure = x["PressureType"].ToString(),
                BillingCode = x["BillingCode"].ToString(),
                DocNum = x["DocNum"].ToString(),
                UoM = x["UomCode"].ToString(),
                ConvertionFactor = x["ConvertionFactor"].ToString(),
                InventoryUom = x["InventoryUom"].ToString(),
                BillingUom = x["BillingUom"].ToString(),
                ScannedDate = x["GasMeterReadingDate"].ToString(),
                U_Previous = x["U_Previous"].ToString(),
                U_Present = x["U_Present"].ToString(),
                U_Consumption = x["U_Consumption"].ToString(),
                U_Method = x["U_Method"].ToString(),
                Remarks = x["Remarks"].ToString(),
            }).OrderByDescending(x => x.Id).ToList();

            return Json(model, JsonRequestBehavior.AllowGet);
        }
    }
}