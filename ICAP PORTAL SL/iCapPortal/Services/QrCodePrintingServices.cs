using CrystalDecisions.CrystalReports.Engine;
//using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;
using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
//using Seagull.BarTender.Print;
//using Seagull.BarTender.Print.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace iCapPortal.Services
{
    public class QrCodePrintingServices : IQrCodePrintingRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public QrCodePrintingViewModel GetBPs()
        {
            var model = new QrCodePrintingViewModel();

            model.QRCodeList = sql.GetData(query.GetGasMeter(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new QrCodePrintingViewModel.QRCode
            {
                BranchCode = x["BranchCode"].ToString(),
                Branch = x["Branch"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                Serial = x["Serial"].ToString(),
                Tenant = x["Tenant"].ToString(),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),

            }).ToList();

            model.WarehouseList = sql.GetData(query.GetWarehouse(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new QrCodePrintingViewModel.Warehouse
            {
                WarehouseCode = x["WhsCode"].ToString(),
                WarehouseName = x["WhsName"].ToString(),
                Serial = x["Serial"].ToString(),
            }).ToList();

            var list = new List<string>();
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                list.Add(printer);
            }
            model.PrinterList = list.Select(x => new QrCodePrintingViewModel.Printer
            {
                Name = x
            }).ToList();

            return model;
        }
        public string Printx(QrCodePrintingViewModel model, string Printer)
        {
            try
            {
                //if (sap.Login())
                //{
                //    string Header = $"\"CardCode\",\"CardName\"\r\n"; ;
                //    string Fields = "";
                //    foreach (var ser in model.Serials.Distinct().Select(x => x.CardCode))
                //    {
                //        //var dataHeader = sql.GetData(query.GetSerials(ser), sql.GetConnection("SAP")).AsEnumerable().Select(x => x["DistNumber"].ToString()).FirstOrDefault(); 
                //        //var dataHeader = sql.GetData(query.GetSerials(ser), sql.GetConnection("SAP")).AsEnumerable().Select(x => new QrCodePrintingViewModel.Serial


                //        var check = sql.GetData(query.GetSerials(ser), sql.GetConnection("SAP")).AsEnumerable().Select(x => x["DistNumber"].ToString()).FirstOrDefault();
                //        if (check is null)  { }
                //        else
                //        {
                //            var dataHeader = sql.GetData(query.GetSerials(ser), sql.GetConnection("SAP")).AsEnumerable().Select(x => new QrCodePrintingViewModel.Serial
                //            {
                //                CardCode = x["DistNumber"].ToString(),
                //                CardName = x["CardName"].ToString()
                //            }).FirstOrDefault();

                //            foreach (var item in model.Serials)
                //            {
                //                Fields += PageDataLayout(dataHeader.CardCode, dataHeader.CardName);
                //            }
                //            var DbPrintString = Header + Fields;
                //            PrintBarcode(model.PrinterName, DbPrintString);
                //            //var result = PostingHelpers.SBOResponse("PATCH", $@"PurchaseOrders({ser})", PostingStringBuilderHelpers.PatchPO("YES"), "DocEntry"); 
                //            //Fields += "";
                //        } 

                //    }

                //    return true;
                //}

                var settings = sql.GetData(query.GetSLSettings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new
                {
                    URL = x["URL"].ToString(),
                    Port = x["Port"].ToString(),
                    ServerName = x["ServerName"].ToString(),
                    ServerType = x["ServerType"].ToString(),
                    ServerIPAddress = x["ServerIPAddress"].ToString(),
                    SAPDatabase = x["SAPDatabase"].ToString(),
                    SAPDBUserID = x["SAPDBUserID"].ToString(),
                    SAPDBPassword = x["SAPDBPassword"].ToString(),
                    SAPUserId = x["SAPUserId"].ToString(),
                    SAPPassword = x["SAPPassword"].ToString(),
                    SAPLicense = x["SAPLicense"].ToString(),
                }).FirstOrDefault();

                var branches = model.Serials.Distinct().Select(x =>  x.Branch).ToList().Select(x => $"'{x}'").ToList();
                var branch = string.Join(",", branches);
                var tenants = model.Serials.Distinct().Select(x => x.Tenant).ToList().Select(x => $"'{x.Replace("'","''")}'").ToList();
                var tenant = string.Join(",", tenants);

                using (CrystalDecisions.CrystalReports.Engine.ReportDocument cryRpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument())
                {
                    string path = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Crystal Report/") + "QRCode.rpt");
                    cryRpt.Load(path, OpenReportMethod.OpenReportByDefault);


                    cryRpt.Refresh();
                    cryRpt.SetDatabaseLogon(settings.SAPUserId, settings.SAPPassword, settings.ServerIPAddress, settings.SAPDatabase);
                    cryRpt.SetParameterValue("@Branch", branch);
                    cryRpt.SetParameterValue("@Tenant", tenant);
                    //cryRpt.DataSourceConnections[0].SetConnection(settings.ServerIPAddress, settings.SAPDatabase, settings.SAPDBUserID, settings.SAPDBPassword);
                    cryRpt.PrintOptions.PrinterName = model.PrinterName;

                    //cryRpt.PrintToPrinter(1, false, 0, 0); // set start and end page to 0 to print all

                    //cryRpt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "QR");
                    var attachmentPath = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Crystal Report/") + "QRCode1.pdf");
                    cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, attachmentPath);


                }
                return "success";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }

        }


        public string PrintWarehouse(QrCodePrintingViewModel model)
        {
            try
            {
                var settings = sql.GetData(query.GetSLSettings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new
                {
                    URL = x["URL"].ToString(),
                    Port = x["Port"].ToString(),
                    ServerName = x["ServerName"].ToString(),
                    ServerType = x["ServerType"].ToString(),
                    ServerIPAddress = x["ServerIPAddress"].ToString(),
                    SAPDatabase = x["SAPDatabase"].ToString(),
                    SAPDBUserID = x["SAPDBUserID"].ToString(),
                    SAPDBPassword = x["SAPDBPassword"].ToString(),
                    SAPUserId = x["SAPUserId"].ToString(),
                    SAPPassword = x["SAPPassword"].ToString(),
                    SAPLicense = x["SAPLicense"].ToString(),
                }).FirstOrDefault();

                var cardcodes = model.Serials.Distinct().Select(x => x.Branch).ToList().Select(x => $"'{x}'").ToList();
                var cardcode = string.Join(",", cardcodes);


                using (CrystalDecisions.CrystalReports.Engine.ReportDocument cryRpt = new CrystalDecisions.CrystalReports.Engine.ReportDocument())
                {
                    string path = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Crystal Report/") + "QRCode - Warehouse.rpt");
                    cryRpt.Load(path, OpenReportMethod.OpenReportByDefault);


                    cryRpt.Refresh();
                    cryRpt.SetDatabaseLogon(settings.SAPUserId, settings.SAPPassword, settings.ServerIPAddress, settings.SAPDatabase);
                    cryRpt.SetParameterValue("@CardCodes", cardcode);
                    //cryRpt.DataSourceConnections[0].SetConnection(settings.ServerIPAddress, settings.SAPDatabase, settings.SAPDBUserID, settings.SAPDBPassword);
                    cryRpt.PrintOptions.PrinterName = model.PrinterName;

                    //cryRpt.PrintToPrinter(1, false, 0, 0); // set start and end page to 0 to print all

                    //cryRpt.ExportToHttpResponse(ExportFormatType.PortableDocFormat, System.Web.HttpContext.Current.Response, false, "QR");
                    var attachmentPath = Path.Combine(System.Web.Hosting.HostingEnvironment.MapPath("~/Crystal Report/") + "QRCode1 - Warehouse.pdf");
                    cryRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, attachmentPath);


                }
                return "success";
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }

        }
        public static string PageDataLayout(string DistNumber, string CardName)
        {
            return $"\"{DistNumber}\",\"{CardName}\"\r\n";
        }

        public void PrintBarcode(string Printer, string Fields)
        {
            string tmpFile = Path.GetTempFileName();
            //var path = db.Settings.Where(x => x.Name == "TEMPLATE_PATH").Select(x => x.Value).FirstOrDefault();
            //var path = "C:/Users/DIREC0093/Desktop/Template/100x50_btv610.btw";

            //var path = HttpContext.Current.Server.MapPath($@"~/Template/");
            //var filename = "100x50_btv610.btw";
            //var filepath = Path.Combine(path, filename);
            //Engine btEngine = new Engine(true);
            //btEngine.Start();
            //LabelFormatDocument btFormat = btEngine.Documents.Open(filepath);
            //btFormat.PrintSetup.PrinterName = Printer;
            //File.WriteAllText(tmpFile, Fields);
            //TextFile tf = new TextFile(btFormat.DatabaseConnections[0].Name);
            //tf.FileName = tmpFile;
            //btFormat.DatabaseConnections.SetDatabaseConnection(tf);
            //btFormat.PrintSetup.ReloadTextDatabaseFields = true;
            //btFormat.Print();
        }
    }
}