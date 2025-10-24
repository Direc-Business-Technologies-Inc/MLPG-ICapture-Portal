using ClosedXML.Excel;
using CrystalDecisions.Shared;
using DirecLayer;
using DomainLayer.Models;
using DomainLayer.ViewModels;
using iCapPortal.Helpers;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using OfficeOpenXml;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Xml;
using System.Xml.Serialization;

namespace iCapPortal.Services
{
    public class MeterReadingServices : IMeterReadingRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        private Documents oDoc;
        private long lRetCode;
        private int lErrCode;
        private string sErrMsg;
        List<MeterReadingViewModel.MeterReading> itemNew = new List<MeterReadingViewModel.MeterReading>();
        List<MobileViewModel.MarketingDocumentRowViewModel> RowItem = new List<MobileViewModel.MarketingDocumentRowViewModel>();
        MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel();
   
        public MeterReadingViewModel GetMeterReadingLogs()
        {
            var model = new MeterReadingViewModel();

            model.MeterReadings = sql.GetData(query.GetMeterReadings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                DocEntry = x["DocEntry"].ToString(),
                ScannedDate = x["CardCode"].ToString(),
                Branch = x["Branch"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString(),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                LineNum = Convert.ToInt32(x["LineNum"].ToString()),
                Meter = x["Meter"].ToString(),
                Pressure = x["Pressure"].ToString(),
            }).ToList();

            return model;
        }
        public MeterReadingViewModel GetLogs()
        {
            var model = new MeterReadingViewModel();
            model.MeterReadings = new List<MeterReadingViewModel.MeterReading>();
            model.MeterReadingsWithDocEntry = new List<MeterReadingViewModel.MeterReading>();
            model.MeterReadingsWithOthers = new List<MeterReadingViewModel.MeterReading>();

            var dateFrom = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
            var dateTo = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");

            //model.MeterReadings = sql.GetData(query.GetSchedVisits(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //model.MeterReadings = sql.GetData(query.GetMeterReadingSAP(dateFrom, dateTo), sql.GetConnection("SAP")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
           
            var sapdb = sql.AppSettings("SAPDatabase");
            var cutof = sql.AppSettings("cutoff");

            var sg = query.GetFilterFields(cutof, "U_CustGrp");

            model.CustomerGroupList = sql.GetData(query.GetFilterFields(cutof, "U_CustGrp"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields 
            {
                FieldName = x["FieldName"].ToString(),
            }).ToList();

            model.BillingList = sql.GetData(query.GetFilterFields(cutof, "Notes"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).ToList();

            model.TenantList = sql.GetData(query.GetFilterFields(cutof, "U_TenantName"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString()
            }).ToList();

            model.PressureList = sql.GetData(query.GetFilterFields(cutof, "U_BillingUoM"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).ToList();

            DataTable dtNDoc = new DataTable();
            dtNDoc = sql.GetData(query.GetMeterReadingAddonNew(cutof), sql.GetConnection("ICapWeb"));
            foreach(DataRow x in dtNDoc.Rows)
            {
                model.MeterReadings.Add(new MeterReadingViewModel.MeterReading
                {
                    Id = x["Id"].ToString(),
                    DocEntry = x["DocEntry"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    Serial = x["Serial"].ToString(),
                    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    //ScannedDateWithTime = x["ScheduledDateWithTime"].ToString(),
                    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                                                         //UoM = x["UoM"].ToString(),
                    Meter = x["Meter"].ToString(),
                    Method = x["Method"].ToString(),
                    ReatingType = x["ReadingType"].ToString(),
                    Remarks = x["Remarks"].ToString(),
                    Status = x["Status"].ToString(),
                    TenantRepresentative = x["TenantRep"].ToString(),
                    Technician = x["Technician"].ToString(),
                    ScanDate = Convert.ToDateTime(x["ScanDate"]).ToString("MM/dd/yyyy"),
                });
            }

            //model.MeterReadings = sql.GetData(query.GetMeterReadingAddonNew(cutof), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    Id = x["Id"].ToString(),
            //    DocEntry = x["DocEntry"].ToString(),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
            //    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    Serial = x["Serial"].ToString(),
            //    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
            //    ScannedDate = x["ScheduledDate"].ToString(),
            //    //ScannedDateWithTime = x["ScheduledDateWithTime"].ToString(),
            //    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
            //    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
            //    //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //    Remarks = x["Remarks"].ToString(),
            //}).OrderByDescending(x => x.Id).ToList();


            DataTable dtWDoc = new DataTable();
            var agas = query.GetMeterReadingAddonNewWithDocEntry(cutof);
            dtWDoc = sql.GetData(query.GetMeterReadingAddonNewWithDocEntry(cutof), sql.GetConnection("ICapWeb"));

            foreach (DataRow x in dtWDoc.Rows)
            {
                model.MeterReadingsWithDocEntry.Add(new MeterReadingViewModel.MeterReading
                {
                    Id = x["Id"].ToString(),
                    DocNum = x["DocNum"].ToString(),
                    DocEntry = x["DocEntry"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    Serial = x["Serial"].ToString(),
                    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                                                         //UoM = x["UoM"].ToString(),
                    Meter = x["Meter"].ToString(),
                    Method = x["Method"].ToString(),
                    ReatingType = x["ReadingType"].ToString(),
                    Remarks = x["Remarks"].ToString(),

                    Status = x["Status"].ToString(),
                    TenantRepresentative = x["TenantRep"].ToString(),
                    Technician = x["Technician"].ToString(),
                    ScanDate = Convert.ToDateTime(x["ScanDate"]).ToString("MM/dd/yyyy"),
                });
            }

            //model.MeterReadingsWithDocEntry = sql.GetData(query.GetMeterReadingAddonNewWithDocEntry(cutof), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    Id = x["Id"].ToString(),
            //    DocNum = x["DocNum"].ToString(),
            //    DocEntry = x["DocEntry"].ToString(),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
            //    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    Serial = x["Serial"].ToString(),
            //    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
            //    ScannedDate = x["ScheduledDate"].ToString(),
            //    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
            //    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
            //    //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //    Remarks = x["Remarks"].ToString(),
            //    Status = x["Status"].ToString(),
            //    TenantRepresentative = x["TenantRep"].ToString(),
            //    Technician = x["Technician"].ToString(),
            //}).OrderByDescending(x => x.Id).ToList();

            model.CustomerGroup2List = sql.GetData(query.GetFilterFields2(cutof, "U_CustGrp"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).ToList();

            model.Billing2List = sql.GetData(query.GetFilterFields2(cutof, "Notes"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).ToList();

            model.Tenant2List = sql.GetData(query.GetFilterFields2(cutof, "U_TenantName"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString()
            }).ToList();

            model.Pressure2List = sql.GetData(query.GetFilterFields2(cutof, "U_BillingUoM"), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).ToList();

            DataTable dtOTH = new DataTable();
            dtOTH = sql.GetData(query.GetMeterReadingAddonNewWithOthers(cutof), sql.GetConnection("ICapWeb"));
            foreach(DataRow x in dtOTH.Rows)
            {
                model.MeterReadingsWithOthers.Add(new MeterReadingViewModel.MeterReading
                {
                    Id = x["Id"].ToString(),
                    DocEntry = x["DocEntry"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    Serial = x["Serial"].ToString(),
                    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                                                         //UoM = x["UoM"].ToString(),
                    Meter = x["Meter"].ToString(),
                    Method = x["Method"].ToString(),
                    ReatingType = x["ReadingType"].ToString(),
                    Remarks = x["Remarks"].ToString(),

                    Status = x["Status"].ToString(),
                    TenantRepresentative = x["TenantRep"].ToString(),
                    Technician = x["Technician"].ToString(),
                    ScanDate = Convert.ToDateTime(x["ScanDate"]).ToString("MM/dd/yyyy"),
                });               
            }

            //model.MeterReadingsWithOthers = sql.GetData(query.GetMeterReadingAddonNewWithOthers(cutof), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    Id = x["Id"].ToString(),
            //    DocEntry = x["DocEntry"].ToString(),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
            //    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    Serial = x["Serial"].ToString(),
            //    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
            //    ScannedDate = x["ScheduledDate"].ToString(),
            //    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
            //    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
            //    //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //    Remarks = x["Remarks"].ToString(),
            //}).OrderByDescending(x => x.Id).ToList();


            return model;
        }


        public string ConvertToDateTime(string date)
        {
            string serial = "";
            DateTime dateNew;

            dateNew = DateTime.ParseExact(date, "dd/MM/yyyy", null);
            return serial;
        }


        public byte[] DataExport(string _arr)
        {
            DataTable dt = new DataTable("List of Meter Reading Reports");
            dt.Columns.AddRange(new DataColumn[19] { 
                                new DataColumn("SAP Doc Num"),
                                new DataColumn("Store"),
                                new DataColumn("Tenant"),
                                new DataColumn("Billing Code"),
                                new DataColumn("Technician"),
                                new DataColumn("Tenant Representative"),
                                new DataColumn("Site Status"),
                                new DataColumn("Pressure"),
                                new DataColumn("UoM"),
                                new DataColumn("Convertion Factor"),
                                new DataColumn("Inventory Uom"),
                                new DataColumn("Billing Uom"),
                                new DataColumn("Scanned Date"),
                                new DataColumn("Previous"),
                                new DataColumn("Present"),
                                new DataColumn("Consumption (M3)"),
                                new DataColumn("Consumption (KG)"),
                                new DataColumn("Method"),
                                new DataColumn("Remarks")
            });

            //var dbdata;
            var model = new ReportViewModel();
            var newReport = new List<ReportViewModel.MeterReadingReports>();
            List<ReportViewModel.MeterReadingReports> itemNewReport = new List<ReportViewModel.MeterReadingReports>();
            string[] arr = _arr.Split(new string[] { "," }, StringSplitOptions.None);
            foreach (var items2 in arr)
            {
                newReport = sql.GetData(query.GetMeterReadingInSOReportByDocNum(items2), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
                {
                    DocNum = x["DocNum"].ToString(),
                    Store = x["Store"].ToString(),
                    Tenant = x["Tenant"].ToString(),
                    BillingCode = x["CardCode"].ToString(),
                    Pressure = x["PressureType"].ToString(),
                    Technician = x["U_Technician"].ToString(),
                    TenantRepresentative = x["U_TenantRep"].ToString(),
                    SiteStatus = x["U_SiteStatus"].ToString(),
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

                foreach (var itemsRep in newReport)
                {
                    itemNewReport.Add(new ReportViewModel.MeterReadingReports
                    {
                        DocNum = itemsRep.DocNum,
                        Store = itemsRep.Store,
                        Tenant = itemsRep.Tenant,
                        BillingCode = itemsRep.BillingCode,
                        Technician = itemsRep.Technician,
                        TenantRepresentative = itemsRep.TenantRepresentative,
                        SiteStatus = itemsRep.SiteStatus,
                        Pressure = itemsRep.Pressure,
                        UoM = itemsRep.UoM,
                        ConvertionFactor = itemsRep.ConvertionFactor,
                        InventoryUom = itemsRep.InventoryUom,
                        BillingUom = itemsRep.BillingUom,
                        ScannedDate = itemsRep.ScannedDate,
                        U_Previous = itemsRep.U_Previous,
                        U_Present = itemsRep.U_Present,
                        U_Consumption = itemsRep.U_Consumption,
                        U_Method = itemsRep.Method,
                        Remarks = itemsRep.Remarks,
                    });
                }
            }

            decimal prevsum = 0;
            decimal pressum = 0;
            decimal consum = 0;
            decimal consumpkg = 0;
            foreach (var dr in itemNewReport)
            {
                decimal.TryParse(dr.ConvertionFactor, out decimal _convfactor);
                decimal.TryParse(dr.U_Consumption, out decimal _consumption);
                var consumkg = _convfactor * _consumption;

                dt.Rows.Add( dr.DocNum, dr.Store, dr.Tenant, dr.BillingCode, dr.Technician, dr.TenantRepresentative, dr.SiteStatus ,dr.Pressure, dr.UoM, dr.ConvertionFactor, dr.InventoryUom, dr.BillingUom,
                    dr.ScannedDate, dr.U_Previous, dr.U_Present, dr.U_Consumption, consumkg,dr.U_Method, dr.Remarks);

                decimal.TryParse(dr.U_Previous, out decimal _prevsum);
                decimal.TryParse(dr.U_Present, out decimal _pressum);
                decimal.TryParse(dr.U_Consumption, out decimal _consum);
                prevsum += _prevsum;
                pressum += _pressum;
                consum += _consum;
                consumpkg += consumkg;
            }

            dt.Rows.Add();
            dt.Rows.Add("GRAND TOTAL", "", "", "", "", "", "", "", "", "", "", "", "", prevsum, pressum, consum, consumpkg, "", "");
            //return dt;
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }


        public MeterReadingViewModel MeterReadings()
        {
            var model = new MeterReadingViewModel();

            //model.MeterReadings = sql.GetData(query.GetMeterReadingAddonNew(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    Id = x["Id"].ToString(),
            //    DocEntry = x["DocEntry"].ToString(),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
            //    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    Serial = x["Serial"].ToString(),
            //    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
            //    ScannedDate = x["ScheduledDateWithTime"].ToString(),
            //    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
            //    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
            //                                         //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //}).OrderByDescending(x => x.Id).ToList();



            return model;
        }


        public MeterReadingViewModel MeterReadingsOthers()
        {
            var model = new MeterReadingViewModel();
            var cutof = sql.AppSettings("cutoff");

            model.MeterReadingsWithOthers = sql.GetData(query.GetMeterReadingAddonNewWithOthers(cutof), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                Id = x["Id"].ToString(),
                DocEntry = x["DocEntry"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                Serial = x["Serial"].ToString(),
                //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                ScannedDate = x["ScheduledDate"].ToString(),
                Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                //UoM = x["UoM"].ToString(),
                Meter = x["Meter"].ToString(),
                Method = x["Method"].ToString(),
                ReatingType = x["ReadingType"].ToString(),
            }).OrderByDescending(x => x.Id).ToList();

            return model;
        }

        public string Printxs(List<MeterReadingViewModel> arr, string path)
        {
            var model = new ReportViewModel();
            var newReport = new List<ReportViewModel.MeterReadingReports>();
            List<ReportViewModel.MeterReadingReports> itemNewReport = new List<ReportViewModel.MeterReadingReports>();
            try
            {
                foreach (var items2 in arr)
                {
                    newReport = sql.GetData(query.GetMeterReadingInSOReport(items2.DocEntry), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
                    {
                        Store = x["Store"].ToString(),
                        Tenant = x["Tenant"].ToString(),
                        Pressure = x["PressureType"].ToString(),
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


                    foreach (var itemsRep in newReport)
                    {
                        itemNewReport.Add(new ReportViewModel.MeterReadingReports
                        {
                            Store = itemsRep.Store,
                            Tenant = itemsRep.Tenant,
                            Pressure = itemsRep.Pressure,
                            UoM = itemsRep.UoM,
                            ConvertionFactor = itemsRep.ConvertionFactor,
                            InventoryUom = itemsRep.InventoryUom,
                            BillingUom = itemsRep.BillingUom,
                            ScannedDate = itemsRep.ScannedDate,
                            U_Previous = itemsRep.U_Previous,
                            U_Present = itemsRep.U_Present,
                            U_Consumption = itemsRep.U_Consumption,
                            U_Method = itemsRep.Method,
                            Remarks = itemsRep.Remarks,
                        });
                    }
                }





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

                ExportHelpers.MeterReadingExportData(itemNewReport, path);
                return "Success";

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }

        }


        public MeterReadingViewModel MeterReadingsPosted()
        {
            var model = new MeterReadingViewModel();
            var cutof = sql.AppSettings("cutoff");
            model.MeterReadingsWithDocEntry = sql.GetData(query.GetMeterReadingAddonNewWithDocEntry(cutof), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                Id = x["Id"].ToString(),
                DocNum = x["DocNum"].ToString(),
                DocEntry = x["DocEntry"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                Serial = x["Serial"].ToString(),
                //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                ScannedDate = x["ScheduledDate"].ToString(),
                Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                //UoM = x["UoM"].ToString(),
                Meter = x["Meter"].ToString(),
                Method = x["Method"].ToString(),
                ReatingType = x["ReadingType"].ToString(),
            }).OrderByDescending(x => x.Id).ToList();

            return model;
        }


        public string GetCardName(string Serial)
        {
            string query = $@"SELECT A.U_TenantName
                            FROM OSRN A where DistNumber = '{Serial}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string serial = "";
            if (row != null)
            {
                serial = row["U_TenantName"].ToString();
            }
            return serial;
        }


        public string GetCustomerGroup(string Serial)
        {
            string query = $@"SELECT A.U_CustGrp
                            FROM OSRN A where DistNumber = '{Serial}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string cg = "";
            if (row != null)
            {
                cg = row["U_CustGrp"].ToString();
            }
            return cg;
        }


        public string GetDocNum(string DocEntry)
        {
            string query = $@"select DocNum from ORDR where DocEntry = '{DocEntry}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string cg = "";
            if (row != null)
            {
                cg = row["DocNum"].ToString();
            }
            return cg;
        }



        public string GetTechnician(string id)
        {
            string query = $@"select CONCAT(firstName,' ', lastName) as FullName from OHEM where empID =  '{id}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string name = "";
            if (row != null)
            {
                name = row["FullName"].ToString();
            }
            return name;
        }

        public string GetBranch(string Serial)
        {
            string query = $@"SELECT A.Notes
                            FROM OSRN A where MnfSerial = '{Serial}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
            string branch = "";
            string serialnew = "";
            if (row != null)
            {
                branch = row["Notes"].ToString();
            }


            //string query2 = $@"select CardFName from OCRD WHERE CardCode = '{serialnew}'";

            //var row2 = sql.GetData(query2, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();


            //if (row2 != null)
            //{
            //    branch = row2["CardFName"].ToString();
            //}

            return branch;
        }

        public string GetCardCode(string Serial)
        {
            string query = $@"SELECT A.Notes
                            FROM OSRN A where MnfSerial = '{Serial}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string serialnew = "";
            if (row != null)
            {
                serialnew = row["Notes"].ToString();
            }

            return serialnew;
        }

        public string GetCardNameNew(string Serial)
        {
            string query = $@"SELECT A.Notes
                            FROM OSRN A where MnfSerial = '{Serial}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string serialnew = "";
            if (row != null)
            {
                serialnew = row["Notes"].ToString();
            }

            string query2 = $@"select CardName from OCRD WHERE CardCode = '{serialnew}'";

            var row2 = sql.GetData(query2, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            string cardname = "";
            if (row2 != null)
            {
                cardname = row2["CardName"].ToString();
            }

            return cardname;

        }


        public MeterReadingViewModel GetLogsWithDateRange(string dateFrom, string dateTo)
        {
            var model = new MeterReadingViewModel();

            if (!String.IsNullOrEmpty(dateFrom) || !String.IsNullOrEmpty(dateTo))
            {
                //var date = DateRange.Split('-');
                //DateTime dateFrom = Convert.ToDateTime(date[0].Trim().ToString());
                //DateTime dateTo = Convert.ToDateTime(date[1].Trim().ToString());
                ////DateTime from = DateTime.ParseExact(dateFrom.ToString(), "MMM dd, yyyy", CultureInfo.InvariantCulture);
                ////DateTime to = DateTime.ParseExact(dateTo.ToString(), "MMM dd, yyyy", CultureInfo.InvariantCulture);

                //DateTime tmpDate = DateTime.ParseExact(Convert.ToDateTime(dateFrom).ToString(), "MMM dd, yyyy", CultureInfo.InvariantCulture);
                //string from = tmpDate.ToString("MMM dd, yyyy");

                //DateTime tmpDate2 = DateTime.ParseExact(Convert.ToDateTime(dateTo).ToString(), "MMM dd, yyyy", CultureInfo.InvariantCulture);
                //string to = tmpDate2.ToString("MMM dd, yyyy");

                //var date = DateRange.Split('-');
                //var d1 = DateTime.ParseExact(date[0].Trim().ToString(), "dd/MM/yyyy", null);
                //var d2 = DateTime.ParseExact(date[1].Trim().ToString(), "dd/MM/yyyy", null);
                var from = Convert.ToDateTime(dateFrom).ToString("dd/MM/yyyy");
                var to = Convert.ToDateTime(dateTo).ToString("dd/MM/yyyy");
                //model.MeterReadings = sql.GetData(query.GetSchedVisits(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
                //model.MeterReadings = sql.GetData(query.GetMeterReadingSAP(from.ToString(), to.ToString()), sql.GetConnection("SAP")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
                //{
                //    DocEntry = Convert.ToInt32(x["Id"].ToString()),
                //    CardCode = x["CardCode"].ToString(),
                //    CardName = x["CardName"].ToString(),
                //    ScannedDate = x["ScheduledDate"].ToString(),
                //    Branch = x["Branch"].ToString(),
                //    Personnel = x["Personnel"].ToString(),
                //    UoM = x["UoM"].ToString(),
                //    Meter = x["Meter"].ToString(),
                //    Method = x["Method"].ToString(),
                //    Tenant = x["Tenant"].ToString(),
                //    Serial = x["Serial"].ToString(),
                //}).ToList();

                model.MeterReadings = sql.GetData(query.GetMeterReadingAddon(dateFrom, dateTo), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
                {
                    Id = x["Id"].ToString(),
                    DocEntry = x["DocEntry"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    Serial = x["Serial"].ToString(),
                    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                                                         //UoM = x["UoM"].ToString(),
                    Meter = x["Meter"].ToString(),
                    //Method = x["Method"].ToString(),
                    ReatingType = x["ReadingType"].ToString(),
                }).ToList();
            }

            return model;
        }

        public MeterReadingViewModel GetLogsx(string CardCode)
        {
            var model = new MeterReadingViewModel();

            model.MeterReadings = sql.GetData(query.GetLogsx(CardCode), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                DocEntry = x["DocEntry"].ToString(),
                ScannedDate = x["ScannedDate"].ToString(),
                CardCode = x["CardCode"].ToString(),
                Branch = x["Branch"].ToString(),
                Personnel = x["Personnel"].ToString(),
                CardName = x["CardName"].ToString(),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                LineNum = Convert.ToInt32(x["LineNum"].ToString()),
                Meter = x["Meter"].ToString(),
                Pressure = x["Pressure"].ToString(),
            }).ToList();
            return model;
        }



        public string GetIdForPosting(List<MeterReadingViewModel> arr, string Price)
        {
            string resultString = ""; string PostRest = ""; string ErrRest = "";
            string meterReading = "";
            string previousAmount = "";

            //var viewModel2 = new MobileViewModel.MarketingDocumentViewModel();
            //var itemRow = new MobileViewModel.MarketingDocumentRowViewModel();
            var billingcodelist = new List<MeterReadingViewModel.MeterReading>();
            foreach (var items2 in arr)
            {
                DataTable dt = new DataTable();
                dt = sql.GetData(query.GetMeterReadingAddonNewId(items2.PostId), sql.GetConnection("ICapWeb"));
                foreach (DataRow dr in dt.Rows)
                {
                    billingcodelist.Add(new MeterReadingViewModel.MeterReading
                    {
                        Id = dr["Id"].ToString(),
                        Branch = dr["Notes"].ToString(),
                    });
                }
            }
            var branchlist = billingcodelist.Select(sel => sel.Branch).Distinct().ToList();
            foreach (var branchcode in branchlist) 
            {
                itemNew = new List<MeterReadingViewModel.MeterReading>();
                RowItem = new List<MobileViewModel.MarketingDocumentRowViewModel>();
                foreach (var billcode in billingcodelist.Where(sel => sel.Branch == branchcode).ToList())
                {
                    foreach (var items2 in arr.Where(sel => sel.PostId == billcode.Id))
                    {
                        var model = new MeterReadingViewModel();
                        var item2 = new List<MeterReadingViewModel.MeterReading>();
                        item2 = sql.GetData(query.GetMeterReadingAddonNewId(items2.PostId), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
                        {
                            Id = x["Id"].ToString(),
                            CardCode = x["Notes"].ToString(),//GetCardCode(x["Serial"].ToString()),
                            CardName = x["Notes"].ToString(),//GetCardNameNew(x["Serial"].ToString()),
                            Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                            Serial = x["Serial"].ToString(),
                            ScannedDate = x["ScheduledDate"].ToString(),
                            Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                            Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                            EmpId = x["PersonnelId"].ToString(),
                            Meter = x["Meter"].ToString(),
                            ReatingType = x["ReadingType"].ToString(),
                            Method = x["Method"].ToString(),
                            AttachmentPath_Acknowledgement = x["Signature"].ToString(),
                            AttachmentPath_GasMeter = x["Image"].ToString(),
                            Remarks = x["Remarks"].ToString(),
                            ItemCode = x["ItemCode"].ToString(),
                            Technician = x["Technician"].ToString(),
                            TenantRepresentative = x["TenantRep"].ToString(),
                            Status = x["Status"].ToString(),
                            ScanDate = x["ScanDate"].ToString(),
                        }).ToList();
                        foreach (var item1 in item2)
                        {
                            itemNew.Add(new MeterReadingViewModel.MeterReading
                            {
                                Id = item1.Id,
                                CardCode = item1.CardCode,
                                CardName = item1.CardName,
                                Tenant = item1.Tenant,
                                Serial = item1.Serial,
                                ScannedDate = item1.ScannedDate,
                                Branch = item1.Branch,
                                Personnel = item1.Personnel,
                                EmpId = item1.EmpId,
                                Meter = item1.Meter,
                                ReatingType = item1.ReatingType,
                                Method = item1.Method,
                                AttachmentPath_Acknowledgement = item1.AttachmentPath_Acknowledgement,
                                AttachmentPath_GasMeter = item1.AttachmentPath_GasMeter,
                                Remarks = item1.Remarks,
                                ItemCode = item1.ItemCode,
                                Technician = item1.Technician,
                                TenantRepresentative = item1.TenantRepresentative,
                                Status = item1.Status,
                                ScanDate = item1.ScanDate,
                            });
                        }
                    }
                }

                foreach (var item in itemNew)
                {
                    var scandate = Convert.ToDateTime(item.ScanDate);
                    viewModel = new MobileViewModel.MarketingDocumentViewModel
                    {
                        AssignedTechnician = item.Personnel,
                        CardCode = item.CardCode,
                        CardName = item.CardName,
                        Method = item.Method,
                        Remarks = item.Remarks,
                        ReadingType = item.ReatingType,
                        EmpId = Convert.ToInt32(item.EmpId),
                        ScannedDate = item.ScannedDate, ////GET FROM THE NEW FIELD AS DATE TYPE
                        Serial = item.Serial,
                        ScanDate = scandate,
                    };
                    RowItem.Add(new MobileViewModel.MarketingDocumentRowViewModel
                    {
                        RefNo = item.Id,
                        ImageArray = Convert.FromBase64String(item.AttachmentPath_GasMeter),
                        SignatureImageArray = Convert.FromBase64String(item.AttachmentPath_Acknowledgement),
                        ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        Meter = item.Meter,
                        Tenant = item.Tenant,
                        Serial = item.Serial,
                        ScannedDate = item.ScannedDate,
                        Method = item.Method,
                        Price = 0,
                        U_Technician = item.Technician,
                        U_TenantRepresentative = item.TenantRepresentative,
                        U_SiteStatus = item.Status,
                    });
                }
                
                string UomCode = "";
                var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles22/";
                var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles22/";
                foreach (var row in RowItem)
                {
                    meterReading = row.Meter.ToString();
                    double meterDouble = Convert.ToDouble(row.Meter.ToString());
                    var serialConversion = GetSerialConversion(row.Serial.ToString(), meterDouble);
                    row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
                    UomCode = serialConversion.BillingUom;
                    row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
                    row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
                    row.Warehouse = serialConversion.Warehouse.ToString();  //GetWarehouseBySerial(viewModel.CardCode);
                    row.Project = GetProjectBySerial(row.Serial);
                    row.BusinessUnit = GetBusinessUnitBySerial(row.Serial);
                    row.Department = GetDepartmemtBySerial(row.Serial);
                    row.Meter = meterReading.ToString();
                }

                string q = $@"SELECT
                                T1.CardCode
                                FROM OSRN T0 INNER JOIN OCRD T1
                                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                                WHERE T0.MnfSerial = '{viewModel.Serial}'";
                DataTable bpDT = new DataTable();
                bpDT = sql.GetData(q, sql.GetConnection("SAP"));

                var CardCode = (bpDT.Rows.Count > 0 ? bpDT.Rows[0].ItemArray[0].ToString() : "");

                string tenant = $@"SELECT
                                T0.U_TenantName
                                FROM OSRN T0 INNER JOIN OCRD T1
                                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                                WHERE T0.MnfSerial = '{viewModel.Serial}'";
                DataTable tnDT = new DataTable();
                tnDT = sql.GetData(tenant, sql.GetConnection("SAP"));
                var tenantName = (tnDT.Rows.Count > 0 ? tnDT.Rows[0].ItemArray[0].ToString() : "");

                int PaymentGroup = (!string.IsNullOrEmpty(CardCode) ? GetPaymentGroup(CardCode) : -1);
                string Remarks = viewModel.Remarks;
                string DocDueDate = viewModel.ScannedDate;

                foreach (var item3 in RowItem)
                {
                    string a = $@"SELECT
                                T0.U_TechnicianName
                                FROM OSRN T0 INNER JOIN OCRD T1
                                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                                WHERE T0.MnfSerial = '{item3.Serial}'";
                    DataTable dtSR = new DataTable();
                    dtSR = sql.GetData(a, sql.GetConnection("SAP"));
                    var Technician = (dtSR.Rows.Count > 0 ? dtSR.Rows[0].ItemArray[0].ToString() : "");


                    string custGroup = $@"SELECT T0.[U_CustGrp] FROM OSRN T0 WHERE T0.[MnfSerial] = '{item3.Serial}'";
                    DataTable dtCRG = new DataTable();
                    dtCRG = sql.GetData(custGroup, sql.GetConnection("SAP"));
                    var CustomerGroup = (dtCRG.Rows.Count > 0 ? dtCRG.Rows[0].ItemArray[0].ToString() : "");
                        
                    string previous = $@"select top 1 ISNULL(b.U_Present, 0) as U_Present from ORDR as a inner join RDR1 as b on a.DocEntry = b.DocEntry
                    where b.SerialNum = '{item3.Serial}' and  a.CANCELED = 'N' order by b.ShipDate desc";
                    DataTable dtMT = new DataTable();
                    dtMT = sql.GetData(previous, sql.GetConnection("SAP"));
                    
                    var previousMeter = dtMT.AsEnumerable().FirstOrDefault();
                    if (previousMeter == null || previousMeter["U_Present"].ToString() == "" || previousMeter["U_Present"].ToString() == null)
                    {
                        previousAmount = item3.Meter.ToString();
                    }
                    else
                    {
                        previousAmount = previousMeter["U_Present"].ToString();
                    }

                    string type = $@"select  T0.ItemCode, T0.ItemName, T1.AltQty,UO.UomCode,T1.BaseQty,OS.U_BillingUoM,
                                    (select UomEntry from OUOM where UomCode = OS.U_InvUOM) as BaseUOMEntry, 
                                    (select UomCode from OUOM where UomCode = OS.U_InvUOM) as BaseUOMCode, 
                                    OS.DistNumber, OS.U_InvUOM, OS.Location as UOMEntry,
                                    ({item3.Meter} / T1.BaseQty) as Quantity
                                    from OITM T0
                                    inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
                                    inner join OUOM UO on T1.UomEntry = UO.UomEntry
                                    inner join OSRN OS on UO.UomEntry = OS.Location
                                    where T0.ItemCode = '{item3.ItemCode}' and OS.DistNumber = '{item3.Serial}'";
                    var BaseUom = sql.GetData(type, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

                    string warehouse = $@"select * from OWHS where WhsCode = '{item3.Warehouse}'";
                    var whs = sql.GetData(warehouse, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
                    decimal cosump = 0;

                    decimal prev = Convert.ToDecimal(previousAmount);
                    decimal newprev = Convert.ToDecimal(item3.Meter.ToString());

                    if (previousAmount != "0.00" || prev != newprev || previousMeter != null)
                    {
                        cosump = Math.Abs(Convert.ToDecimal(newprev) - Convert.ToDecimal(prev));
                    }
                    else
                    {
                        cosump = Math.Abs(Convert.ToDecimal(newprev));
                    }
                    decimal qtyInv = Math.Abs(Convert.ToDecimal(cosump) * Convert.ToDecimal(BaseUom["BaseQty"].ToString()));


                    item3.LineTotal = Convert.ToDouble(Price) * Convert.ToDouble(cosump.ToString());
                    item3.ItemCode = item3.ItemCode;
                    item3.Price = Convert.ToDouble(Price);
                    if (previousMeter == null || prev == newprev)
                    {
                        item3.Quantity = Convert.ToDouble(newprev);
                    }
                    else
                    {
                        item3.Quantity = Convert.ToDouble(cosump.ToString());
                    }
                    item3.WarehouseCode = item3.Warehouse;
                    item3.UomEntry = item3.UomEntry;
                    item3.Serial = item3.Serial;
                    item3.InventoryQuantity = Convert.ToDouble(qtyInv.ToString());
                    item3.Meter = item3.Meter;
                    item3.WarehouseName = whs["WhsName"].ToString();
                    item3.OcrCode = GetBusinessUnitBySerial(item3.Serial); //BusinessUnit
                    item3.Project = GetProjectBySerial(item3.Serial); //project
                    item3.OcrCode2 = GetDepartmemtBySerial(item3.Serial); //department
                    item3.U_Present = item3.Meter;
                    item3.U_Previous = previousAmount.ToString();
                    item3.U_Consumption = cosump.ToString();
                    item3.Method = item3.Method;
                    item3.AssignedTechnician = Technician;
                    item3.U_ScannedDate = item3.ScannedDate.ToString();
                    item3.U_CustomerGroup = CustomerGroup.ToString();
                    item3.U_API_Vendor = item3.Tenant.ToString();
                    item3.U_ICAP = $"Y";
                    item3.U_Serial = item3.Serial;
                    if (BaseUom["U_BillingUoM"].ToString() == "KG")
                    {
                        item3.U_BillingUoM = $"KG";
                    }
                    else
                    {
                        item3.U_BillingUoM = $"M3";
                    }
                    if (item3.Uom.Contains("HP"))
                    {
                        item3.U_PressureType = $"High";
                    }
                    else if (item3.Uom.Contains("LP"))
                    {
                        item3.U_PressureType = $"Low";
                    }
                    else if (item3.Uom.Contains("SP"))
                    {
                        item3.U_PressureType = $"SP";
                    }
                    else
                    {
                        item3.U_PressureType = $"NONE";
                    }
                }

                DateTime.TryParse(sql.AppSettings("cutoff"), out DateTime cutoff);
                string curduedatenew = DateTime.Now.ToString("yyyy-MM-dd");
                string scandatenew = viewModel.ScanDate.ToString("yyyy-MM-dd");
                string DocDueDateNew = (viewModel.ScanDate < cutoff ? curduedatenew : scandatenew);
                //UPDATED TO SL
                if (RowItem.Count > 0 && !string.IsNullOrEmpty(CardCode))
                {
                    var result = "";
                    if (PostingHelpers.LoginAction())
                    {
                        result = PostingHelpers.SBOResponse("POST", $@"Orders",
                        PostingStringBuilderHelpers.PostBySalesOrder(viewModel, RowItem, Price, CardCode, tenantName, PaymentGroup,
                        Remarks, DocDueDateNew), "DocEntry");

                        if (result != null || result != "")
                        {
                            string msg = ""; bool rst = false; string _docentry = "";
                            if (result.Contains("error")) { msg = result; rst = false; ErrRest = " Error "; }
                            else { msg = "Posted successfully."; rst = true; _docentry = result; PostRest = "Posted successfully."; }
                            foreach (var items2 in itemNew)
                            {
                                CreateTransactionLogs(msg, rst, _docentry, Convert.ToInt32(items2.Id));
                            }
                            //return "Posted successfully.";
                            //PostRest += $@"{branchcode} | ";
                            
                        }
                        else
                        {
                            //return "Error: " + result;
                            //ErrRest += $@"{branchcode} | ";
                            ErrRest = " Error ";
                        }
                    }
                    else
                    {
                        return "Failed to connect in SAP.";
                    }
                }
                else { ErrRest += $@"{branchcode} | "; }
            }
            //if (result.ToLower().Contains("error"))
            //{
            //    return result;
            //}

            //SAPAccess sap = new SAPAccess();
            //if (sap.Login())
            //{
            //    var result = CreateDocument2(BoObjectTypes.oOrders, meterReading, arr, Price);
            //    //var result = "Posted Successfully";
            //    string docEntry = "";
            //    bool isSuccess = false;
            //    //bool isSuccess = true;
            //    resultString = result;

            //    if (resultString.Contains("Successfully"))
            //    {
            //        SAPAccess.oCompany.GetNewObjectCode(out docEntry);
            //        isSuccess = true;
            //        foreach (var items2 in arr)
            //        {
            //            CreateTransactionLogs(result, isSuccess, docEntry, Convert.ToInt32(items2.PostId));
            //        }
            //    }
            //    else
            //    {
            //        isSuccess = false;
            //        resultString = "Failed to Post " + result;

            //        foreach (var items2 in arr)
            //        {
            //            CreateTransactionLogs2(result, isSuccess, "0", Convert.ToInt32(items2.PostId));
            //        }
            //        return resultString;
            //    }

            //}
            //else
            //{
            //    return "Failed to connect in SAP.";
            //}
            //}

            //}
            resultString =  $@"{(string.IsNullOrEmpty(PostRest) ? "" : $@" {PostRest} ")} {(string.IsNullOrEmpty(ErrRest) ? "" : $@" With {ErrRest}")} ";
            
            return resultString;
        }


        public string CreateTransactionLogs(string Message, bool IsSuccess, string DocEntry, int id)
        {

            var item = db.TransactionLogs.Where(x => x.Id == id).FirstOrDefault();
            if (item != null)
            {
                item.Message = Message;
                item.IssSuccess = IsSuccess;
                item.DocEntry = DocEntry;
                db.SaveChanges();
            }
            return "Successfully Posted!";
        }


        public string CreateTransactionLogs2(string Message, bool IsSuccess, string DocEntry, int id)
        {

            var item = db.TransactionLogs.Where(x => x.Id == id).FirstOrDefault();
            if (item != null)
            {
                item.Message = Message;
                db.SaveChanges();
            }
            return "Failed Posted!";
        }

        public string GetDepartmemtBySerial(string serial)
        {
            string department = $@"SELECT	
				a.OcrCode2
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            DataTable dtIM = new DataTable();
            dtIM = sql.GetData(department, sql.GetConnection("SAP"));
            string item = (dtIM.Rows.Count > 0 ? dtIM.Rows[0].ItemArray[0].ToString() : "");
            return item;
        }

        public string GetProjectBySerial(string serial)
        {
            string project = $@"SELECT	
				a.Project
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            DataTable dtIM = new DataTable();
            dtIM = sql.GetData(project, sql.GetConnection("SAP"));
            string item = (dtIM.Rows.Count > 0 ? dtIM.Rows[0].ItemArray[0].ToString() : "");
            return item;
        }

        public string GetBusinessUnitBySerial(string serial)
        {
            string Business = $@"SELECT	
				a.OcrCode
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            DataTable dtIM = new DataTable();
            dtIM = sql.GetData(Business, sql.GetConnection("SAP"));
            var item = (dtIM.Rows.Count > 0 ? dtIM.Rows[0].ItemArray[0].ToString() : "");
            return item;
        }

        public MobileViewModel.SerialConversionViewModel GetSerialConversion(string CardCode, double MeterReading)
        {
            string ItemCode = AppConfig.AppSettings("GasMeterCode");

            //string q = $@"SELECT DISTINCT ItemCode FROM OSRN WHERE MnfSerial = '{CardCode}'";
            //var item = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();
            //string query = $"select DistNumber,Location,U_InvOUM from OSRN where DistNumber = '{CardCode}'";
            //string query = $@"select T0.ItemCode, T0.ItemName, T1.AltQty, UO.UomCode, T1.BaseQty,
            //                  (select UomEntry from OUOM where UomCode = OS.U_InvOUM) as BaseUOMEntry, 
            //                  (select UomCode from OUOM where UomCode = OS.U_InvOUM) as BaseUOMCode, OS.DistNumber,OS.U_InvOUM from OITM T0
            //                  inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
            //                  inner join OUOM UO on T1.UomEntry = UO.UomEntry
            //                  inner join OSRN OS on UO.UomCode = OS.Location
            //                  where T0.ItemCode = 'TRA-00010' and OS.DistNumber = '{CardCode}'";

            string query = $@"select  T0.ItemCode, T0.ItemName, T1.AltQty,UO.UomCode,T1.BaseQty,
                                 (select UomEntry from OUOM where UomCode = OS.U_InvUOM) as BaseUOMEntry, 
                                 (select UomCode from OUOM where UomCode = OS.U_InvUOM) as BaseUOMCode, 
                                 OS.DistNumber, OS.U_InvUOM, OS.Location as UOMEntry,
                                 ({MeterReading} / T1.BaseQty) as Quantity
                                 from OITM T0
                                 inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
                                 inner join OUOM UO on T1.UomEntry = UO.UomEntry
                                 inner join OSRN OS on UO.UomEntry = OS.Location
                                 where T0.ItemCode = '{ItemCode}' and OS.DistNumber = '{CardCode}'";

            //string query = $@"EXEC sp_usr_GetSerialConversion @ItemCode = '{ItemCode}', @DistNumber = '{CardCode}', @meterReading = {MeterReading}; ";

            var Conversion = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.SerialConversionViewModel
            {
                AltQty = Convert.ToDouble(x["AltQty"].ToString()),
                BaseQty = Convert.ToDouble(x["BaseQty"].ToString()),
                Quantity = Convert.ToDouble(x["Quantity"].ToString()),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                BillingUom = x["UomCode"].ToString(),
                BaseUom = x["BaseUOMCode"].ToString(),
                InventoryUom = x["U_InvUOM"].ToString(),
                SerialNumber = x["DistNumber"].ToString(),
                UomEntry = Convert.ToInt32(x["UOMEntry"].ToString()),
                Warehouse = GetWarehouseBySerial(CardCode),
            }).FirstOrDefault();

            return Conversion;
        }


        public string GetWarehouseBySerial(string serial)
        {
            string warehouse =
                    $@"SELECT	
				    a.WhsCode
				    FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
					Where e.MnfSerial = '{serial}'";
            DataTable dtIM = new DataTable();
            dtIM = sql.GetData(warehouse, sql.GetConnection("SAP"));
            var item = (dtIM.Rows.Count > 0 ? dtIM.Rows[0].ItemArray[0].ToString() : "");
            return item;
        }

        public string CreateDocument2(BoObjectTypes document,
            string meter, List<MeterReadingViewModel> arr, string Price)
        {
            try
            {
                string meterReading = "";
                string previousAmount = "";
                var model = new MeterReadingViewModel();
                List<MeterReadingViewModel.MeterReading> itemNew = new List<MeterReadingViewModel.MeterReading>();
                List<MobileViewModel.MarketingDocumentRowViewModel> RowItem = new List<MobileViewModel.MarketingDocumentRowViewModel>();
                MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel();
                var item2 = new List<MeterReadingViewModel.MeterReading>();
                var viewModel2 = new MobileViewModel.MarketingDocumentViewModel();
                var itemRow = new MobileViewModel.MarketingDocumentRowViewModel();
                foreach (var items2 in arr)
                {
                    item2 = sql.GetData(query.GetMeterReadingAddonNewId(items2.PostId), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
                    {
                        Id = x["Id"].ToString(),
                        CardCode = x["Notes"].ToString(),//GetCardCode(x["Serial"].ToString()),
                        CardName = x["Notes"].ToString(),//GetCardNameNew(x["Serial"].ToString()),
                        Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                        Serial = x["Serial"].ToString(),
                        ScannedDate = x["ScheduledDate"].ToString(),
                        Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                        Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                        EmpId = x["PersonnelId"].ToString(),
                        Meter = x["Meter"].ToString(),
                        ReatingType = x["ReadingType"].ToString(),
                        Method = x["Method"].ToString(),
                        AttachmentPath_Acknowledgement = x["Signature"].ToString(),
                        AttachmentPath_GasMeter = x["Image"].ToString(),
                        Remarks = x["Remarks"].ToString(),
                        ItemCode = x["ItemCode"].ToString(),
                    }).ToList();

                    foreach (var item1 in item2)
                    {
                        itemNew.Add(new MeterReadingViewModel.MeterReading
                        {
                            Id = item1.Id,
                            CardCode = item1.CardCode,
                            CardName = item1.CardName,
                            Tenant = item1.Tenant,
                            Serial = item1.Serial,
                            ScannedDate = item1.ScannedDate,
                            Branch = item1.Branch,
                            Personnel = item1.Personnel,
                            EmpId = item1.EmpId,
                            Meter = item1.Meter,
                            ReatingType = item1.ReatingType,
                            Method = item1.Method,
                            AttachmentPath_Acknowledgement = item1.AttachmentPath_Acknowledgement,
                            AttachmentPath_GasMeter = item1.AttachmentPath_GasMeter,
                            Remarks = item1.Remarks,
                            ItemCode = item1.ItemCode,
                        });
                    }




                }
                foreach (var item in itemNew)
                {
                    viewModel = new MobileViewModel.MarketingDocumentViewModel
                    {
                        AssignedTechnician = item.Personnel,
                        CardCode = item.CardCode,
                        CardName = item.CardName,
                        Method = item.Method,
                        Remarks = item.Remarks,
                        ReadingType = item.ReatingType,
                        EmpId = Convert.ToInt32(item.EmpId),
                        ScannedDate = Convert.ToString(item.ScannedDate),
                        Serial = item.Serial,
                        //Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
                        //        {
                        //            new MobileViewModel.MarketingDocumentRowViewModel
                        //            {
                        //                ImageArray = Convert.FromBase64String(item.AttachmentPath_GasMeter),
                        //                SignatureImageArray = Convert.FromBase64String(item.AttachmentPath_Acknowledgement),
                        //                ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        //                Meter = item.Meter,
                        //                Price = 0,
                        //            }
                        //        }
                    };

                    RowItem.Add(new MobileViewModel.MarketingDocumentRowViewModel
                    {
                        ImageArray = Convert.FromBase64String(item.AttachmentPath_GasMeter),
                        SignatureImageArray = Convert.FromBase64String(item.AttachmentPath_Acknowledgement),
                        ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        Meter = item.Meter,
                        Tenant = item.Tenant,
                        Serial = item.Serial,
                        ScannedDate = item.ScannedDate,
                        Method = item.Method,
                        Price = 0,
                    });

                }
                string UomCode = "";
                var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles22/";
                var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles22/";
                foreach (var row in RowItem)
                {
                    meterReading = row.Meter.ToString();
                    double meterDouble = Convert.ToDouble(row.Meter.ToString());
                    var serialConversion = GetSerialConversion(row.Serial.ToString(), meterDouble);
                    row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
                    UomCode = serialConversion.BillingUom;
                    row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
                    row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
                    row.Warehouse = serialConversion.Warehouse.ToString();  //GetWarehouseBySerial(viewModel.CardCode);
                    row.Project = GetProjectBySerial(row.Serial);
                    row.BusinessUnit = GetBusinessUnitBySerial(row.Serial);
                    row.Department = GetDepartmemtBySerial(row.Serial);
                    row.Meter = meterReading.ToString();

                    //row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                    //row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

                    //string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                    //string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

                    //CreateDirectory(gasMeterDirectory);
                    //CreateDirectory(acknowledgementDirectory);

                    //string filename = $"M-{row.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                    //string acknowledgeFilename = $"A-{row.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                    //var filePath = Path.Combine(gasMeterDirectory, filename);
                    //var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                    //row.ImagePath = filePath.ToString();
                    //row.AcknowledgeImagePath = acknowledgeFilePath.ToString();

                    //row.FileName = filename;
                    //row.AcknowledgeFileName = acknowledgeFilename.ToString();

                    //row.Image.Save(filePath, ImageFormat.Jpeg);
                    //row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                    //viewModel.FileName = acknowledgeFilename;
                    //viewModel.FilePath = acknowledgeFilePath;
                }

                string q = $@"SELECT
                                T1.CardCode
                                FROM OSRN T0 INNER JOIN OCRD T1
                                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                                WHERE T0.MnfSerial = '{viewModel.Serial}'";
                var CardCode = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();




                string tenant = $@"SELECT
                               T0.U_TenantName
                                FROM OSRN T0 INNER JOIN OCRD T1
                                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                                WHERE T0.MnfSerial = '{viewModel.Serial}'";
                var tenantName = sql.GetData(tenant, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

                oDoc = SAPAccess.oCompany.GetBusinessObject(document);
                oDoc.CardCode = CardCode;
                //string docdate = Convert.ToDateTime(viewModel.ScannedDate).ToString("dd/MM/yyyy");
                //DateTime docduedate = DateTime.ParseExact(docdate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                oDoc.DocDueDate = Convert.ToDateTime(viewModel.ScannedDate);
                oDoc.PaymentGroupCode = GetPaymentGroup(CardCode);
                //oDoc.DocTotal = 0;

                // oDoc.DiscountPercent = 0.000000;
                oDoc.Address = "";
                oDoc.UserFields.Fields.Item("Comments").Value = viewModel.Remarks;
                oDoc.UserFields.Fields.Item("U_ICAP").Value = $"Y";
                //oDoc.UserFields.Fields.Item("U_TenantName").Value = tenantName.ToString();
                //oDoc.UserFields.Fields.Item("U_GasMeterSerial").Value = viewModel.CardCode;
                oDoc.UserFields.Fields.Item("U_Remarks").Value = $"Posted via ICAPTURE Web Portal last {DateTime.Now}";
                //oDoc.UserFields.Fields.Item("U_ScannedDate").Value = viewModel.ScannedDate.ToString();
                //oDoc.UserFields.Fields.Item("U_Method").Value = viewModel.Method;
                //oDoc.UserFields.Fields.Item("U_AssignedTechnician").Value = Technician;
                //oDoc.UserFields.Fields.Item("U_CustGroup").Value = CustomerGroup.ToString();
                var oLines = oDoc.Lines;


                //foreach (var itemsNew in itemNew)
                //{
                foreach (var item3 in RowItem)
                {
                    string a = $@"SELECT
                                T0.U_TechnicianName
                                FROM OSRN T0 INNER JOIN OCRD T1
                                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                                WHERE T0.MnfSerial = '{item3.Serial}'";
                    var Technician = sql.GetData(a, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

                    string custGroup = $@"SELECT T0.[U_CustGrp] FROM OSRN T0 WHERE T0.[MnfSerial] = '{item3.Serial}'";
                    var CustomerGroup = sql.GetData(custGroup, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

                    string previous = $@"select top 1 ISNULL(b.U_Present, 0) as U_Present from ORDR as a inner join RDR1 as b on a.DocEntry = b.DocEntry
                    where b.SerialNum = '{item3.Serial}' and  a.CANCELED = 'N' order by b.ShipDate desc";
                    var previousMeter = sql.GetData(previous, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

                    if (previousMeter == null || previousMeter["U_Present"].ToString() == "" || previousMeter["U_Present"].ToString() == null)
                    {
                        previousAmount = item3.Meter.ToString();
                    }
                    else
                    {
                        previousAmount = previousMeter["U_Present"].ToString();
                    }


                    string type = $@"select  T0.ItemCode, T0.ItemName, T1.AltQty,UO.UomCode,T1.BaseQty,OS.U_BillingUoM,
                                 (select UomEntry from OUOM where UomCode = OS.U_InvUOM) as BaseUOMEntry, 
                                 (select UomCode from OUOM where UomCode = OS.U_InvUOM) as BaseUOMCode, 
                                 OS.DistNumber, OS.U_InvUOM, OS.Location as UOMEntry,
                                 ({item3.Meter} / T1.BaseQty) as Quantity
                                 from OITM T0
                                 inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
                                 inner join OUOM UO on T1.UomEntry = UO.UomEntry
                                 inner join OSRN OS on UO.UomEntry = OS.Location
                                 where T0.ItemCode = '{item3.ItemCode}' and OS.DistNumber = '{item3.Serial}'";
                    var BaseUom = sql.GetData(type, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

                    string warehouse = $@"select * from OWHS where WhsCode = '{item3.Warehouse}'";
                    var whs = sql.GetData(warehouse, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
                    decimal cosump = 0;

                    decimal prev = Convert.ToDecimal(previousAmount);
                    decimal newprev = Convert.ToDecimal(item3.Meter.ToString());

                    if (previousAmount != "0.00" || prev != newprev || previousMeter != null)
                    {
                        cosump = Math.Abs(Convert.ToDecimal(newprev) - Convert.ToDecimal(prev));
                    }
                    else
                    {
                        cosump = Math.Abs(Convert.ToDecimal(newprev));
                    }
                    decimal qtyInv = Math.Abs(Convert.ToDecimal(cosump) * Convert.ToDecimal(BaseUom["BaseQty"].ToString()));



                    oDoc.Lines.LineTotal = Convert.ToDouble(Price) * Convert.ToDouble(cosump.ToString());
                    oLines.ItemCode = item3.ItemCode;
                    oLines.Price = Convert.ToDouble(Price);
                    if (previousMeter == null || prev == newprev)
                    {
                        oLines.Quantity = Convert.ToDouble(newprev);
                    }
                    else
                    {
                        oLines.Quantity = Convert.ToDouble(cosump.ToString());
                    }
                    oLines.WarehouseCode = item3.Warehouse;
                    //oLines.DiscountPercent = 0.000000;
                    oLines.UoMEntry = item3.UomEntry;
                    oLines.SerialNum = item3.Serial;
                    oLines.InventoryQuantity = Convert.ToDouble(qtyInv.ToString());
                    oLines.UserFields.Fields.Item("U_Meter").Value = item3.Meter;
                    //oLines.UserFields.Fields.Item("U_AttachmentMeter").Value = item3.FileName;
                    //oLines.UserFields.Fields.Item("U_AttachmentAcknowledgement").Value = item3.AcknowledgeFileName;
                    oLines.UserFields.Fields.Item("U_WhsName").Value = whs["WhsName"].ToString();
                    oLines.UserFields.Fields.Item("OcrCode").Value = GetBusinessUnitBySerial(item3.Serial); //BusinessUnit
                    oLines.UserFields.Fields.Item("Project").Value = GetProjectBySerial(item3.Serial); //project
                    oLines.UserFields.Fields.Item("OcrCode2").Value = GetDepartmemtBySerial(item3.Serial); //department
                    oLines.UserFields.Fields.Item("U_Present").Value = item3.Meter;
                    oLines.UserFields.Fields.Item("U_Previous").Value = previousAmount.ToString();
                    oLines.UserFields.Fields.Item("U_Consumption").Value = cosump.ToString();
                    oLines.UserFields.Fields.Item("U_Method").Value = item3.Method;
                    oLines.UserFields.Fields.Item("U_AssignedTechnician").Value = Technician;
                    oLines.UserFields.Fields.Item("U_ScannedDate").Value = item3.ScannedDate.ToString();
                    oLines.UserFields.Fields.Item("U_CustomerGroup").Value = CustomerGroup.ToString();
                    oLines.UserFields.Fields.Item("U_API_Vendor").Value = item3.Tenant.ToString();
                    oLines.UserFields.Fields.Item("U_ICAP").Value = $"Y";
                    oLines.UserFields.Fields.Item("U_Serial").Value = item3.Serial;
                    if (BaseUom["U_BillingUoM"].ToString() == "KG")
                    {
                        oLines.UserFields.Fields.Item("U_BillingUoM").Value = $"KG";
                    }
                    else
                    {
                        oLines.UserFields.Fields.Item("U_BillingUoM").Value = $"M3";
                    }
                    if (item3.Uom.Contains("HP"))
                    {
                        oLines.UserFields.Fields.Item("U_PressureType").Value = $"High";
                    }
                    else if (item3.Uom.Contains("LP"))
                    {
                        oLines.UserFields.Fields.Item("U_PressureType").Value = $"Low";
                    }
                    else if (item3.Uom.Contains("SP"))
                    {
                        oLines.UserFields.Fields.Item("U_PressureType").Value = $"SP";
                    }
                    else
                    {
                        oLines.UserFields.Fields.Item("U_PressureType").Value = $"NONE";
                    }
                    oLines.Add();


                }
                //  }

                lRetCode = oDoc.Add();
                if (lRetCode != 0)
                {
                    SAPAccess.oCompany.GetLastError(out lErrCode, out sErrMsg);
                    return "Failed Posted " + sErrMsg;
                    //return SAPAccess.oCompany.GetLastErrorDescription();
                }
                else
                {
                    return "Posted Successfully.";
                }
            }
            catch (Exception ex)
            {

                return "Failed Posted " + ex;
            }

            //    foreach (var item in model.MeterReadings)
            //    {
            //        MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel
            //        {
            //            AssignedTechnician = item.Personnel,
            //            CardCode = item.CardCode,
            //            CardName = item.CardName,
            //            Method = item.Method,
            //            Remarks = item.Remarks,
            //            ReadingType = item.ReatingType,
            //            EmpId = Convert.ToInt32(item.EmpId),
            //            ScannedDate = item.ScannedDate,
            //            Serial = item.Serial,
            //            Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
            //            {
            //                new MobileViewModel.MarketingDocumentRowViewModel
            //                {
            //                    ImageArray = Convert.FromBase64String(item.AttachmentPath_GasMeter),
            //                    SignatureImageArray = Convert.FromBase64String(item.AttachmentPath_Acknowledgement),
            //                    ItemCode = AppConfig.AppSettings("GasMeterCode"),
            //                    Meter = item.Meter,
            //                    Price = 0,
            //                }
            //            }
            //        };


            //        var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            //        var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            //        foreach (var row in viewModel.Rows)
            //        {
            //            meterReading = row.Meter.ToString();
            //            double meterDouble = Convert.ToDouble(row.Meter.ToString());
            //            var serialConversion = GetSerialConversion(viewModel.Serial.ToString(), meterDouble);
            //            row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
            //            row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
            //            row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
            //            row.Warehouse = serialConversion.Warehouse.ToString();  //GetWarehouseBySerial(viewModel.CardCode);
            //            row.Project = GetProjectBySerial(viewModel.Serial);
            //            row.BusinessUnit = GetBusinessUnitBySerial(viewModel.Serial);
            //            row.Department = GetDepartmemtBySerial(viewModel.Serial);
            //            row.Meter = meterReading.ToString();

            //            row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
            //            row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

            //            string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
            //            string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

            //            CreateDirectory(gasMeterDirectory);
            //            CreateDirectory(acknowledgementDirectory);

            //            string filename = $"M-{viewModel.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
            //            string acknowledgeFilename = $"A-{viewModel.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

            //            var filePath = Path.Combine(gasMeterDirectory, filename);
            //            var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

            //            row.ImagePath = filePath.ToString();
            //            row.AcknowledgeImagePath = acknowledgeFilePath.ToString();

            //            row.FileName = filename;
            //            row.AcknowledgeFileName = acknowledgeFilename.ToString();

            //            row.Image.Save(filePath, ImageFormat.Jpeg);
            //            row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

            //            viewModel.FileName = acknowledgeFilename;
            //            viewModel.FilePath = acknowledgeFilePath;


            //            viewModel.Rows.Add(row);
            //        }

            //        string q = $@"SELECT
            //                T1.CardCode
            //                FROM OSRN T0 INNER JOIN OCRD T1
            //                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
            //                WHERE T0.MnfSerial = '{viewModel.Serial}'";
            //        var CardCode = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            //        string a = $@"SELECT
            //                T0.U_TechnicianName
            //                FROM OSRN T0 INNER JOIN OCRD T1
            //                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
            //                WHERE T0.MnfSerial = '{viewModel.Serial}'";
            //        var Technician = sql.GetData(a, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            //        string custGroup = $@"SELECT T0.[U_CustGrp] FROM OSRN T0 WHERE T0.[MnfSerial] = '{viewModel.Serial}'";
            //        var CustomerGroup = sql.GetData(custGroup, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            //        string previous = $@"select top 1 ISNULL(b.U_Present, 0) as U_Present from ORDR as a inner join RDR1 as b on a.DocEntry = b.DocEntry
            //    where a.U_GasMeterSerial = '{viewModel.Serial}' order by DocDueDate desc";
            //        var previousMeter = sql.GetData(previous, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            //        if (previousMeter == null) { previousAmount = "0.00"; } else { previousAmount = previousMeter["U_Present"].ToString(); }

            //        string tenant = $@"SELECT
            //               T0.U_TenantName
            //                FROM OSRN T0 INNER JOIN OCRD T1
            //                ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
            //                WHERE T0.MnfSerial = '{viewModel.Serial}'";
            //        var tenantName = sql.GetData(tenant, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            //        oDoc = SAPAccess.oCompany.GetBusinessObject(document);
            //        oDoc.CardCode = CardCode;
            //        oDoc.DocDueDate = Convert.ToDateTime(viewModel.ScannedDate);
            //        oDoc.PaymentGroupCode = GetPaymentGroup(CardCode);
            //        oDoc.DocTotal = 0;
            //        oDoc.Lines.LineTotal = 0;
            //        oDoc.Address = "";
            //        oDoc.UserFields.Fields.Item("Comments").Value = viewModel.Remarks;
            //        oDoc.UserFields.Fields.Item("U_ICAP").Value = $"Y";
            //        //oDoc.UserFields.Fields.Item("U_TenantName").Value = tenantName.ToString();
            //        //oDoc.UserFields.Fields.Item("U_GasMeterSerial").Value = viewModel.CardCode;
            //        oDoc.UserFields.Fields.Item("U_Remarks").Value = $"Posted via ICAPTURE Web last {DateTime.Now}";
            //        //oDoc.UserFields.Fields.Item("U_ScannedDate").Value = viewModel.ScannedDate.ToString();
            //        //oDoc.UserFields.Fields.Item("U_Method").Value = viewModel.Method;
            //        //oDoc.UserFields.Fields.Item("U_AssignedTechnician").Value = Technician;
            //        //oDoc.UserFields.Fields.Item("U_CustGroup").Value = CustomerGroup.ToString();
            //        var oLines = oDoc.Lines;


            //        foreach (var itemsNew in model.MeterReadings)
            //        {
            //            foreach (var item3 in viewModel.Rows)
            //            {
            //                string type = $@"select  T0.ItemCode, T0.ItemName, T1.AltQty,UO.UomCode,T1.BaseQty,
            //                 (select UomEntry from OUOM where UomCode = OS.U_InvOUM) as BaseUOMEntry, 
            //                 (select UomCode from OUOM where UomCode = OS.U_InvOUM) as BaseUOMCode, 
            //                 OS.DistNumber, OS.U_InvOUM, OS.Location as UOMEntry,
            //                 ({itemsNew.Meter} / T1.BaseQty) as Quantity
            //                 from OITM T0
            //                 inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
            //                 inner join OUOM UO on T1.UomEntry = UO.UomEntry
            //                 inner join OSRN OS on UO.UomEntry = OS.Location
            //                 where T0.ItemCode = '{itemsNew.ItemCode}' and OS.DistNumber = '{itemsNew.Serial}'";
            //                var BaseUom = sql.GetData(type, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            //                string warehouse = $@"select * from OWHS where WhsCode = '{item3.Warehouse}'";
            //                var whs = sql.GetData(warehouse, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            //                decimal cosump = Math.Abs(Convert.ToDecimal(itemsNew.Meter) - Convert.ToDecimal(previousAmount));
            //                decimal qtyInv = Math.Abs(Convert.ToDecimal(cosump) * Convert.ToDecimal(BaseUom["BaseQty"].ToString()));
            //                oLines.ItemCode = itemsNew.ItemCode;
            //                oLines.GrossPrice = Convert.ToDouble(Price);
            //                oLines.Quantity = Convert.ToDouble(cosump.ToString());
            //                oLines.UserFields.Fields.Item("U_Meter").Value = itemsNew.Meter;
            //                oLines.UserFields.Fields.Item("U_AttachmentMeter").Value = item3.FileName;
            //                oLines.UserFields.Fields.Item("U_AttachmentAcknowledgement").Value = item3.AcknowledgeFileName;
            //                oLines.WarehouseCode = item3.Warehouse;
            //                oLines.UserFields.Fields.Item("U_WhsName").Value = whs["WhsName"].ToString();
            //                oLines.UserFields.Fields.Item("OcrCode").Value = ""; //BusinessUnit
            //                oLines.UserFields.Fields.Item("Project").Value = ""; //project
            //                oLines.UserFields.Fields.Item("OcrCode2").Value = ""; //department
            //                oLines.UoMEntry = item3.UomEntry;
            //                oLines.UserFields.Fields.Item("U_Present").Value = itemsNew.Meter;
            //                oLines.UserFields.Fields.Item("U_Previous").Value = previousAmount.ToString();
            //                oLines.UserFields.Fields.Item("U_Consumption").Value = cosump.ToString();
            //                oLines.UserFields.Fields.Item("U_Method").Value = viewModel.Method;
            //                oLines.UserFields.Fields.Item("U_AssignedTechnician").Value = Technician;
            //                oLines.UserFields.Fields.Item("U_ScannedDate").Value = Convert.ToDateTime(viewModel.ScannedDate.ToString());
            //                oLines.UserFields.Fields.Item("U_CustomerGroup").Value = CustomerGroup.ToString();
            //                oLines.UserFields.Fields.Item("U_API_Vendor").Value = tenantName.ToString();
            //                oLines.InventoryQuantity = Convert.ToDouble(qtyInv.ToString());
            //                if (item3.Uom.Contains("HP"))
            //                {
            //                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"High";
            //                }
            //                else if (item3.Uom.Contains("LP"))
            //                {
            //                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"Low";
            //                }
            //                else if (item3.Uom.Contains("SP"))
            //                {
            //                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"SP";
            //                }
            //                else
            //                {
            //                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"NONE";
            //                }
            //                oLines.Add();
            //            }
            //        }

            //    }



            //}



            //lRetCode = oDoc.Add();
            //if (lRetCode != 0)
            //{
            //    SAPAccess.oCompany.GetLastError(out lErrCode, out sErrMsg);
            //    return "Failed Posted " + sErrMsg;
            //    //return SAPAccess.oCompany.GetLastErrorDescription();
            //}
            //else
            //{
            //    return "Posted Successfully.";
            //}
        }


        public int GetPaymentGroup(string CardCode)
        {
            string query = $@"select T0.CardName, T0.GroupNum, T1.PymntGroup  from OCRD T0 join OCTG T1 on T0.GroupNum = T1.GroupNum where T0.CardCode = '{CardCode}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            int groupCode = 0;
            if (row != null)
            {
                groupCode = Convert.ToInt32(row["GroupNum"].ToString());
            }
            return groupCode;
        }

        public void CreateDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                Console.WriteLine("That path exists already.");
                return;
            }

            DirectoryInfo di = Directory.CreateDirectory(path);

        }

        public MeterReadingViewModel GetMeterReadingDetails(string id)
        {
            var model = new MeterReadingViewModel();
            //model.ImgMeter = sql.GetData(query.GetImageFIleName(docEntry), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => x["img"].ToString()).FirstOrDefault();

            //model.MeterDetails = sql.GetData(query.GetMeterReadingDocEntry(id), sql.GetConnection("SAP")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    DocEntry = Convert.ToInt32(x["Id"].ToString()),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),
            //    ScannedDate = x["ScheduledDate"].ToString(),
            //    Branch = x["Branch"].ToString(),
            //    Personnel = x["Personnel"].ToString(),
            //    UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //}).FirstOrDefault();

            model.MeterDetails = sql.GetData(query.GetMeterReadingAddonByDocEntry(id), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                Id = x["Id"].ToString(),
                DocEntry = x["DocEntry"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = GetCardName(x["Serial"].ToString()),
                Tenant = GetCardName(x["Serial"].ToString()),
                Serial = x["Serial"].ToString(),
                //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                ScannedDate = x["ScheduledDate"].ToString(),
                Branch = GetBranch(x["Serial"].ToString()),
                Personnel = GetTechnician(x["PersonnelId"].ToString()),
                //UoM = x["UoM"].ToString(),
                Meter = x["Meter"].ToString(),
                //Method = x["Method"].ToString(),
                ReatingType = x["ReadingType"].ToString(),
            }).FirstOrDefault();

            var img = sql.GetData(query.GetImageFIleName(id), sql.GetConnection("ICapWeb")).AsEnumerable() is null ? " "
                : sql.GetData(query.GetImageFIleName(id), sql.GetConnection("ICapWeb")).AsEnumerable().
                Select(x => x["img"].ToString()).FirstOrDefault();
            model.ImgMeter = String.IsNullOrEmpty(img) ? " " : img.Replace("~", "");

            return model;
        }

        public MeterReadingViewModel GetMeterReadingDetailsSign(string id)
        {
            var model = new MeterReadingViewModel();
            model.MeterDetails = sql.GetData(query.GetMeterReadingAddonByDocEntry(id), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                Id = x["Id"].ToString(),
                DocEntry = x["DocEntry"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = GetCardName(x["Serial"].ToString()),
                Tenant = GetCardName(x["Serial"].ToString()),
                Serial = x["Serial"].ToString(),
                ScannedDate = x["ScheduledDate"].ToString(),
                Branch = GetBranch(x["Serial"].ToString()),
                Personnel = GetTechnician(x["PersonnelId"].ToString()),
                Meter = x["Meter"].ToString(),
                ReatingType = x["ReadingType"].ToString(),
            }).FirstOrDefault();

            var img = sql.GetData(query.GetAcknowledgementFIleName2(id), sql.GetConnection("ICapWeb")).AsEnumerable() is null ? " "
                : sql.GetData(query.GetAcknowledgementFIleName2(id), sql.GetConnection("ICapWeb")).AsEnumerable().
                Select(x => x["img"].ToString()).FirstOrDefault();
            model.AcknowledgementMeter = String.IsNullOrEmpty(img) ? " " : img.Replace("~", "");

            return model;
        }

        public MeterReadingViewModel GetMeterReadingDetails(MeterReadingViewModel model)
        {
            var status = sql.GetData(query.CheckifClose(model.DocEntry), sql.GetConnection("SAP")).AsEnumerable() is null ? "C" : sql.GetData(query.CheckifClose(model.DocEntry), sql.GetConnection("SAP")).AsEnumerable().Select(x => x["DocStatus"].ToString()).FirstOrDefault();
            model.MeterReadings = sql.GetData(query.GetMeterReadingDocEntry(model.DocEntry), sql.GetConnection("SAP")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            {
                DocEntry = x["Id"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString(),
                ScannedDate = x["ScheduledDate"].ToString(),
                Branch = x["Branch"].ToString(),
                Personnel = x["Personnel"].ToString(),
                UoM = x["UoM"].ToString(),
                Meter = x["Meter"].ToString(),
                Method = x["Method"].ToString(),
            }).ToList();
            return model;
        }

        public string UpdateMeter(MeterReadingViewModel model)
        {
            try
            {
                //    oDoc = SAPAccess.oCompany.GetBusinessObject(BoObjectTypes.oOrders);
                //    oDoc.GetByKey(Convert.ToInt32(model.DocEntry));
                //    oDoc.Lines.SetCurrentLine(0);
                //    oDoc.Lines.UserFields.Fields.Item("U_Meter").Value = model.MeterValue;
                //    lRetCode = oDoc.Update();
                //    if (lRetCode == 0)
                //    {
                int Id = Convert.ToInt32(model.DocEntry.ToString());
                var update = db.TransactionLogs.Where(x => x.Id == Id).FirstOrDefault();
                update.Meter = model.MeterValue;
                db.Entry(update).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                // }
                return "success";
            }
            catch (Exception ex)
            {
                return $@"error : {ex}";
            }
        }

        public MeterReadingViewModel FilterMeterReading(string asofdate, string branch, string tenant, string pressure)
        {
            var model = new MeterReadingViewModel();
            model.MeterReadings = new List<MeterReadingViewModel.MeterReading>();
            DataTable dt = new DataTable();
            var cutof = sql.AppSettings("cutoff");
            dt = sql.GetData(query.FilterMeterReading(asofdate, cutof, branch, tenant, pressure), sql.GetConnection("ICapWeb"));
            foreach(DataRow x in dt.Rows)
            {
                model.MeterReadings.Add(new MeterReadingViewModel.MeterReading
                {
                    Id = x["Id"].ToString(),
                    DocEntry = x["DocEntry"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    Serial = x["Serial"].ToString(),
                    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    //ScannedDateWithTime = x["ScheduledDateWithTime"].ToString(),
                    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                                                         //UoM = x["UoM"].ToString(),
                    Meter = x["Meter"].ToString(),
                    Method = x["Method"].ToString(),
                    ReatingType = x["ReadingType"].ToString(),
                    Remarks = x["Remarks"].ToString(),

                    Technician = x["Technician"].ToString(),
                    TenantRepresentative = x["TenantRep"].ToString(),
                    Status = x["Status"].ToString(),
                    ScanDate = Convert.ToDateTime(x["ScanDate"].ToString()).ToString("MM/dd/yyyy"),
            });
            }
            //model.MeterReadings = sql.GetData(query.FilterMeterReading(asofdate, branch, tenant, pressure), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    Id = x["Id"].ToString(),
            //    DocEntry = x["DocEntry"].ToString(),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
            //    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    Serial = x["Serial"].ToString(),
            //    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
            //    ScannedDate = x["ScheduledDate"].ToString(),
            //    //ScannedDateWithTime = x["ScheduledDateWithTime"].ToString(),
            //    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
            //    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
            //    //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //    Remarks = x["Remarks"].ToString(),
            //}).OrderByDescending(x => x.Id).ToList();
            return model;
        }
        public MeterReadingViewModel FilterMeterDocEntry(string asofdate, string branch, string tenant, string pressure)
        {
            var model = new MeterReadingViewModel();
            model.MeterReadings = new List<MeterReadingViewModel.MeterReading>();
            DataTable dt = new DataTable();
            var cutof = sql.AppSettings("cutoff");
            dt = sql.GetData(query.FilterMeterDocEntry(asofdate, cutof, branch, tenant, pressure), sql.GetConnection("ICapWeb"));
            foreach (DataRow x in dt.Rows)
            {
                model.MeterReadings.Add(new MeterReadingViewModel.MeterReading
                {
                    Id = x["Id"].ToString(),
                    DocEntry = x["DocEntry"].ToString(),
                    DocNum = x["DocNum"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
                    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
                    Serial = x["Serial"].ToString(),
                    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    //ScannedDateWithTime = x["ScheduledDateWithTime"].ToString(),
                    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
                    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
                                                         //UoM = x["UoM"].ToString(),
                    Meter = x["Meter"].ToString(),
                    Method = x["Method"].ToString(),
                    ReatingType = x["ReadingType"].ToString(),
                    Remarks = x["Remarks"].ToString(),

                    Technician = x["Technician"].ToString(),
                    TenantRepresentative = x["TenantRep"].ToString(),
                    Status = x["Status"].ToString(),
                    ScanDate = Convert.ToDateTime(x["ScanDate"].ToString()).ToString("MM/dd/yyyy"),
                });
            }
            //model.MeterReadings = sql.GetData(query.FilterMeterDocEntry(asofdate, branch, tenant, pressure), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
            //{
            //    Id = x["Id"].ToString(),
            //    DocEntry = x["DocEntry"].ToString(),
            //    DocNum = x["DocNum"].ToString(),
            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    CustomerGroup = x["U_CustGrp"].ToString(),//GetCustomerGroup(x["Serial"].ToString()),
            //    Tenant = x["U_TenantName"].ToString(),//GetCardName(x["Serial"].ToString()),
            //    Serial = x["Serial"].ToString(),
            //    //ScannedDate = DateTime.ParseExact(x["ScheduledDate"].ToString(), "MM/dd/YYYY", CultureInfo.InvariantCulture).ToString(),
            //    ScannedDate = x["ScheduledDate"].ToString(),
            //    //ScannedDateWithTime = x["ScheduledDateWithTime"].ToString(),
            //    Branch = x["Notes"].ToString(),//GetBranch(x["Serial"].ToString()),
            //    Personnel = x["FullName"].ToString(),//GetTechnician(x["PersonnelId"].ToString()),
            //    //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //    Remarks = x["Remarks"].ToString(),                
            //}).OrderByDescending(x => x.Id).ToList();
            return model;
        }
        public MeterReadingViewModel FilterField(string asofdate, string basefield, string basevalue, string filterfield)
        {            
            var cutof = sql.AppSettings("cutoff");
            var model = new MeterReadingViewModel();

            model.FilterField = sql.GetData(query.GetFilterFields(asofdate, basefield, basevalue, filterfield), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).OrderBy(x=> x.FieldName).ToList();

            return model;
        }

        public MeterReadingViewModel FilterField2(string asofdate, string basefield, string basevalue, string filterfield)
        {
            var cutof = sql.AppSettings("cutoff");
            var model = new MeterReadingViewModel();

            model.FilterField = sql.GetData(query.GetFilterFields2(asofdate, basefield, basevalue, filterfield), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.FilterFields
            {
                FieldName = x["FieldName"].ToString(),
            }).OrderBy(x => x.FieldName).ToList();

            return model;
        }
    }
}