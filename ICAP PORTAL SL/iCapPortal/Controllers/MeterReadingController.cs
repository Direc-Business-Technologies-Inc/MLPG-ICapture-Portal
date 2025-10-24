using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace iCapPortal.Controllers
{
    [SessionCheck]

    public class MeterReadingController : Controller
    {
        // GET: MeterReading
        public MsSqlAccess sql = new MsSqlAccess();
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IMeterReadingRepository _repo;
        private readonly IDataHelperRepository _datarepo;
        public MeterReadingController(IMeterReadingRepository mrrepo, IDataHelperRepository datarepo)
        {
            _repo = mrrepo;
            _datarepo = datarepo;
        }


        public FileResult Export(string Data)
        {
            return File(_repo.DataExport(Data), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $@"{"MeterReadingReport_"}{DateTime.Now.ToString("MMddyyyy")}.xlsx");

        }


        [HttpPost]
        public JsonResult GenerateReportss(List<MeterReadingViewModel> Data)
        {
            //System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider);

            //PdfDocument document = new PdfDocument();
            //PdfPage page = document.AddPage();
            var path = db.Settings.Where(x => x.Title == "Reports").Select(x => x.Value).FirstOrDefault();
            var directory = new DirectoryInfo(Server.MapPath(path));

            if (directory.Exists == false)
            {
                directory.Create();
            }
            return Json(_repo.Printxs(Data, Server.MapPath(path)), JsonRequestBehavior.AllowGet);

            //return Json(true);
        }

        public ActionResult Index()
        {
            return View(_repo.GetLogs());
        }

        public JsonResult MeterReadings()
        {
            //var jsonResult = Json(_repo.MeterReadings(), JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = Int32.MaxValue;
            return Json(_repo.MeterReadings(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MeterReadingsOthers()
        {
            return Json(_repo.MeterReadingsOthers(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult MeterReadingsPosted()
        {
            return Json(_repo.MeterReadingsPosted(), JsonRequestBehavior.AllowGet);
        }

        public JsonResult FindDetails(string id)
        {
            return Json(_repo.GetMeterReadingDetails(id));
        }

        public JsonResult FindDetailsSign(string id)
        {
            return Json(_repo.GetMeterReadingDetailsSign(id));
        }
        public JsonResult FindHistory(string CardCode)
        {
            return Json(_repo.GetLogsx(CardCode));
        }
        public JsonResult FindWithDate(string datefrom, string dateto)
        {
            return Json(_repo.GetLogsWithDateRange(datefrom, dateto), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetMeterReadingDetails(MeterReadingViewModel model)
        {
            return Json(_repo.GetMeterReadingDetails(model));
        }

        public JsonResult GetIdForPosting(List<MeterReadingViewModel> Data, string Price)
        {
            return Json(_repo.GetIdForPosting(Data, Price), JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateMeter(MeterReadingViewModel model)
        {
            return Json(_repo.UpdateMeter(model));
        }

        public JsonResult FilterMeterReading(string asofdate, string branch, string tenant, string pressure)
        {
            return Json(_repo.FilterMeterReading(asofdate, branch, tenant, pressure), JsonRequestBehavior.AllowGet);
        }
        public JsonResult FilterMeterDocEntry(string asofdate, string branch, string tenant, string pressure)
        {
            return Json(_repo.FilterMeterDocEntry(asofdate, branch, tenant, pressure), JsonRequestBehavior.AllowGet);
        }
        
        public JsonResult FilterField(string asofdate, string basefield, string basevalue, string filterfield)
        {
            return Json(_repo.FilterField(asofdate, basefield, basevalue, filterfield), JsonRequestBehavior.AllowGet);
        }
        public JsonResult FilterField2(string asofdate, string basefield, string basevalue, string filterfield)
        {
            return Json(_repo.FilterField2(asofdate, basefield, basevalue, filterfield), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GenerateMeter(string Data)
        {
            try
            {
                ReportDocument rd = new ReportDocument();
                string reportPath = ControllerContext.HttpContext.Server.MapPath("~/Crystal Report/MeterReadingReportNew.rpt");
                rd.Load(reportPath);

                CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinitions crParameterdef;
                crParameterdef = rd.DataDefinition.ParameterFields;
                foreach (CrystalDecisions.CrystalReports.Engine.ParameterFieldDefinition def in crParameterdef)
                {
                    ////FILTER ONLY THE MAIN REPORT; SUB Report will skip
                    if (def.ReportName == "")
                    {
                        if (def.Name.ToLower().Contains("docentry") || def.Name.ToLower().Contains("dockey"))
                        {
                            rd.SetParameterValue(def.Name, "");
                        }                        
                        else
                        {
                            if (def.ParameterValueKind == ParameterValueKind.StringParameter)
                            {
                                string[] arr = Data.Split(new string[] { "," }, StringSplitOptions.None);

                                rd.SetParameterValue(def.Name, Data);
                            }
                        }
                    }
                }

                var reportName = Path.GetFileNameWithoutExtension(reportPath);
                //rd.SetDatabaseLogon(setting.CRDBUser, setting.CRDBPassword, setting.CRServer, setting.CRDBName);
                
                var userid = "sa";
                var userpw = "Sb1@mlpg";
                var userip = "192.168.10.250";
                var userdb = "ICapWeb_LiveNew";

                var constr = sql.GetConnection("ICapWeb");
                string[] datarr = constr.Split(new string[] { ";" }, StringSplitOptions.None);
                ////OVERWRITE DECLARED VALUE FROM CONFIGURATION
                foreach (var data in datarr)
                {
                    var _dstart = data.IndexOf("="); 
                    var _dlen = data.Length;
                    if (data.ToLower().Contains("source")) { userip = data.Substring(data.IndexOf("=") + 1); }
                    else if (data.ToLower().Contains("catalog")) { userdb = data.Substring(data.IndexOf("=") + 1); }
                    else if (data.ToLower().Contains("user")) { userid = data.Substring(data.IndexOf("=") + 1); }
                    else if (data.ToLower().Contains("password")) { userpw = data.Substring(data.IndexOf("=") + 1); }                    
                }
  
                rd.SetDatabaseLogon(userid, userpw, userip, userdb);
                rd.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, reportName);
                return View();
            }
            catch (Exception ex)
            {
                return View();
            }
        }
    }
}