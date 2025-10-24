using ClosedXML.Excel;
using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace iCapPortal.Controllers
{
    [SessionCheck]
    public class HomeController : Controller
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IHomeRepository _repo;
        private readonly IDataHelperRepository _datarepo;

        public HomeController(IHomeRepository repo, IDataHelperRepository datarepo)
        {
            _repo = repo;
            _datarepo = datarepo;
        }

        public ActionResult Index()
        {
            return View(_repo.GetLogs());
        }



        public JsonResult GetAllSites()
        {
            return Json(_repo.GetAllSites());
        }

        public JsonResult GetCriticalTankss()
        {
            return Json(_repo.GetCriticalTankss());
        }


        public JsonResult TechSchedules()
        {
            return Json(_repo.TechSchedules());
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }


        [HttpPost]
        public FileResult ExportData(ScheduledVisitViewModel.ListOfSites model2)
        {
            var model = new ScheduledVisitViewModel();

            //var item2 = new List<ScheduledVisitViewModel.ListOfSites>();
            //var data;
            //item2 = sql.GetData(query.GetAllSites(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.ListOfSites
            //{
            //    Branch = x["Branch"].ToString(),
            //    Transacted = "", // x["Description"].ToString(),
            //    NoOfTenants = x["TotalNoOfTenants"].ToString(),
            //    Consumptions = "", //x["ForeignName"].ToString(),

            //}).ToList();

            //foreach (var item1 in item2)
            //{
            //     model.AllListOfSites = sql.GetData(query.GetAllSites(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.ListOfSites
            //    {
            //        Branch = x["Branch"].ToString(),
            //        Transacted = GetTransacted(item1.Branch), 
            //        NoOfTenants = x["TotalNoOfTenants"].ToString(),
            //        Consumptions = GetConsumption(item1.Branch), //x["ForeignName"].ToString(),
            //    }).ToList();
            //}


            //model.AllListOfSites = sql.GetData(query.GetAllSites(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.ListOfSites
            //{
            //    Branch = x["Branch"].ToString(),
            //    Transacted = x["Transacted"].ToString(),
            //    NoOfTenants = x["TotalNoOfTenants"].ToString(),
            //    Consumptions = x["Consumption"].ToString(),

            //}).ToList();


            //model.AllListOfSites = item2.Select(x => new ScheduledVisitViewModel.ListOfSites
            //{
            //    Branch = x.Branch,
            //    Transacted = GetTransacted(x.Branch),
            //    NoOfTenants = x.NoOfTenants,
            //    Consumptions = GetConsumption(x.Branch), //x["ForeignName"].ToString(),
            //}).ToList();



            MsSqlAccess dataAccess = new MsSqlAccess();
            ScheduledVisitViewModel.ListOfSites st = new ScheduledVisitViewModel.ListOfSites();
            XLWorkbook wb = new XLWorkbook();
            var data = sql.GetData(query.GetAllSites(), sql.GetConnection("SAP"));
            var ws = wb.Worksheets.Add("List Of Sites");
            ws = DesignWorkSheetReport2(ws, data);
            ws.Columns().AdjustToContents();
            MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $@"List Of Sites_{DateTime.Now.ToString("yyyy-MM-dd")}.xlsx");
        }

        public string GetTransacted(string branch)
        {
            string query = $@"SELECT COUNT(c.U_CustomerGroup) as Transacted, REPLACE(C.U_CustomerGroup,'''','') as CustomerGroup FROM  ORDR AS B 
                    inner join RDR1 as C on B.DocEntry = C.DocEntry WHERE B.U_Remarks LIKE '%ICAP%' and REPLACE(C.U_CustomerGroup,'''','') = '{branch}'
                    GROUP BY c.U_CustomerGroup,  C.U_CustomerGroup";
            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
            string transact = "";
            if (row != null)
            {
                transact = row["Transacted"].ToString();
            }
            return transact;
        }

        public string GetConsumption(string branch)
        {
            string query = $@"SELECT SUM(C.U_Consumption) as Consumption FROM  ORDR AS B 
                    inner join RDR1 as C on B.DocEntry = C.DocEntry WHERE B.U_Remarks LIKE '%ICAP%' and REPLACE(C.U_CustomerGroup,'''','') = '{branch}'";
            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
            string consumption = "";
            if (row != null)
            {
                consumption = row["Consumption"].ToString() + "KG";
            }
            return consumption;
        }

        public static IXLWorksheet DesignWorkSheetReport2(IXLWorksheet ws, DataTable data)
        {
            XLWorkbook.DefaultStyle.Font.FontName = "Arial";
            XLWorkbook.DefaultStyle.Font.FontSize = 18;
            ws.Style.Font.SetFontName("Arial").Font.SetFontSize(9);
            ws.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            var col2 = 1;
            var rowLine2 = 3;
            var TotalColumn = ws.Column(2);
            //header
            ws.Row(1).InsertRowsAbove(3);
            ws.Rows(1, 1).Style.Fill.BackgroundColor = XLColor.Yellow;
            ws.Range("A1").Value = "List Of Sites";
            ws.Range("A1").Style.Border.RightBorder = XLBorderStyleValues.Thin;
            ws.Range("A1").Style.Font.SetFontName("Arial").Font.SetFontSize(14);
            ws.Range("A1").Style.Font.Bold = true;

            ws.Cell(rowLine2, 1).Value = data.Rows;
            foreach (DataColumn column in data.Columns)
            {
                ws.Cell(rowLine2, col2).Value = column.ColumnName;
                ws.Cell(rowLine2, col2).Style.Fill.BackgroundColor = XLColor.Violet;
                ws.Cell(rowLine2, col2).Style.Font.Bold = true;
                ws.Cell(rowLine2, col2).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                // ws.Cell(rowLine2, 5).Style.NumberFormat.Format = "$ #,##0.00";
                ws.Cell(rowLine2, col2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                ws.Cell(rowLine2, col2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                ws.Cell(rowLine2, col2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                ws.Cell(rowLine2, col2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                col2++;

            }
            return ws;
        }


        public JsonResult CreateCookie()
        {
            HttpCookie StudentCookies = new HttpCookie("StudentCookies");
            StudentCookies.Value = "hallo";
            StudentCookies.Expires = DateTime.Now.AddHours(1);
            var z = StudentCookies.Value.ToString();
            Response.Cookies.Add(StudentCookies);
            var val = Request.Cookies["StudentCookies"].Value;
            //string language = Request.Cookies["StudentCookies"].GetValues();
            //  var xxx = HttpCookieCollection.KeysCollection("StudentCookies");
            if (Request.Cookies["StudentCookies"] != null)
            {
                // Your cookie exists - grab your value and create your List
                List<string> yourList = Request.Cookies["StudentCookies"].Value.Split(',').Select(x => x.ToString()).ToList();

                // Use your list here
            }
            var xxxx = HttpContext.Session.SessionID;

            string ip = HttpContext.Request.UserHostAddress;

            var eklabu = HttpContext.Request.UserHostName;
            System.Web.HttpContext context = System.Web.HttpContext.Current;
            string ipAddress = context.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (!string.IsNullOrEmpty(ipAddress))
            {
                string[] addresses = ipAddress.Split(',');
                if (addresses.Length != 0)
                {
                    var s = addresses[0];
                }
            }

            var c = context.Request.ServerVariables["REMOTE_ADDR"];

            return Json(z);
        }

        public JsonResult GetSchedules(string SchedType, string Status)
        {
            return Json(_repo.GetSchedules(SchedType, Status));
        }

        public JsonResult ResetSchedules()
        {
            return Json(_repo.ResetSchedules());
        }
    }
}