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

namespace iCapPortal.Services
{
    public class ReportServices : IReportRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        public ReportViewModel GetData()
        {
            ReportViewModel model = new ReportViewModel();
            //var val = "";
            //foreach (var item in db.GasTanks.Select(x => x.Serial).Distinct().ToArray())
            //{
            //    val = val + $@"'{item}',";
            //}
            //model.BpList = sql.GetData(query.GetBpReports(val.Remove(val.Length - 1)), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.Bp
            //{

            //    CardCode = x["CardCode"].ToString(),
            //    CardName = x["CardFName"].ToString(),

            //}).ToList();
            model.MeterReadingReportss = sql.GetData(query.GetMeterReadingInSOReportNew(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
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
            return model;
        }


        public ReportViewModel MeterReadingReports()
        {
            var model = new ReportViewModel();

            //model.MeterReadingReportss = sql.GetData(query.GetMeterReadingAddonNew(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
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
            //                                         //UoM = x["UoM"].ToString(),
            //    Meter = x["Meter"].ToString(),
            //    Method = x["Method"].ToString(),
            //    ReatingType = x["ReadingType"].ToString(),
            //}).OrderByDescending(x => x.Id).ToList();

            model.MeterReadingReportss = sql.GetData(query.GetMeterReadingInSOReportNew(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ReportViewModel.MeterReadingReports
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

            return model;
        }



        public ReportViewModel GetLogsWithDateRange(string DateRange)
        {
            ReportViewModel model = new ReportViewModel();
            if (!String.IsNullOrEmpty(DateRange))
            {
                var date = DateRange.Split('-');
                var dateFrom = Convert.ToDateTime(date[0].Trim().ToString());
                var dateTo = Convert.ToDateTime(date[1].Trim().ToString());
                var val = "";
                var xxx = db.TruckMeters.AsEnumerable().Where(x => x.ReadDate >= dateFrom && x.ReadDate <= dateTo).OrderBy(x => x.ReadDate.Date).Select(x => new { 
                ReadDate = x.ReadDate,
                Serial = x.Serial}).Distinct().ToArray();

                foreach(var item in xxx)
                {
                    val = val + $@"'{item.Serial}',";
                }
               
                //foreach (var item in db.GasTanks.Where(x => x.ReadDate >= dateFrom && x.ReadDate <= dateTo).OrderBy(x => x.ReadDate).Select(x => x.Serial).Distinct().ToArray())
                //{
                //    val = val + $@"'{item}',";
                //}

                if (val == "")
                {
                    model.BpList = sql.GetData(query.GetBpReports(val), sql.GetConnection("SAP"))?.AsEnumerable()?.Select(x => new ReportViewModel.Bp
                    {
                        CardCode = x["CardCode"].ToString(),
                        CardName = x["CardFName"].ToString(),
                    }).ToList();
                }
                else
                {
                    model.BpList = sql.GetData(query.GetBpReports(val.Remove(val.Length - 1)), sql.GetConnection("SAP"))?.AsEnumerable()?.Select(x => new ReportViewModel.Bp
                    {
                        CardCode = x["CardCode"].ToString(),
                        CardName = x["CardFName"].ToString(),
                    }).ToList();
                }
            }
            return model;
        }

        public string Export(ReportViewModel model)
        {
            try
            {
                model.Records = new List<ReportViewModel.Record>();
                model.CardName = sql.GetData(query.GetBpName(model.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(y => y["CardFName"]).FirstOrDefault().ToString();
                // var whs = sql.GetData(query.GetReportWhs(model.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(x => new
                // {
                //     WhsCode = x["WhsCode"].ToString(),
                //     Store = x["U_Store"].ToString(),
                //     TankNum = x["U_TankNum"].ToString()
                // }).ToList();
                //foreach (var item in whs)
                //{

                //    var gastank = db.GasTanks.Where(x => x.Serial == item.WhsCode).ToList();
                //    if (string.IsNullOrEmpty(item.TankNum) || item.TankNum == "1")
                //    {

                //        foreach (var row in gastank)
                //        {
                //            ReportViewModel.Record record = new ReportViewModel.Record();
                //            var _liters = sql.GetData(query.GetTankLiters(item.WhsCode, row.Reading),
                //                          sql.GetConnection("SAP")).AsEnumerable() is null ? "0" : sql.GetData(query.GetTankLiters(item.WhsCode, row.Reading),
                //                          sql.GetConnection("SAP")).AsEnumerable().Select(y => y["Liters"]).FirstOrDefault();
                //            record.ReadDate = row.ReadDate.ToString("dd-MMMM");
                //            record.Personnel = row.AssignedTechnician;
                //            record.Tank1Percent = row.Reading;
                //            record.Tank1SubTotal = Convert.ToString(_liters);
                //            record.Tank1Kg = (Convert.ToDouble(_liters) * 0.559).ToString();
                //            record.Tank2Percent = "0";
                //            record.Tank2SubTotal = "0";
                //            record.Tank2Kg = "0";
                //            model.Records.Add(record);
                //        }
                //    }
                //    else
                //    {
                //        foreach (var row in gastank)
                //        {
                //            var update = model.Records.Where(x => x.ReadDate == row.ReadDate.ToString("dd-MMMM")).AsEnumerable().FirstOrDefault();
                //            var _liters = sql.GetData(query.GetTankLiters(item.WhsCode, row.Reading),
                //                          sql.GetConnection("SAP")).AsEnumerable() is null ? "0" : sql.GetData(query.GetTankLiters(item.WhsCode, row.Reading),
                //                          sql.GetConnection("SAP")).AsEnumerable().Select(y => y["Liters"]).FirstOrDefault();

                //            update.Tank2Percent = row.Reading;
                //            update.Tank2SubTotal = (string)_liters;
                //            update.Tank2Kg = (Convert.ToDouble(_liters) * 0.559).ToString();

                //        }
                //    }

                //}
                return ExportHelpers.ExportData(model);
            }
            catch (Exception ex)
            {
                return "error";
            }
        }


        public string NewExport(ReportViewModel model, string DateRange,string path)
        {
            try
            {
                model.Records = new List<ReportViewModel.Record>();

                foreach(var item in model.BpList)
                {
                    model.CardName = sql.GetData(query.GetBpName(item.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(y => y["CardFName"]).FirstOrDefault().ToString();                  
                }

                return ExportHelpers.ExportData2(model, DateRange,path);
            }
            catch (Exception ex)
            {
                return "error";
            }
        }


        public bool NewExportReport2(ReportViewModel model, string DateRange)
        {
            try
            {
                model.Records = new List<ReportViewModel.Record>();

                foreach (var item in model.BpList)
                {
                    model.CardName = sql.GetData(query.GetBpName(item.CardCode), sql.GetConnection("SAP"))?.AsEnumerable()?.Select(y => y["CardFName"])?.FirstOrDefault().ToString();

                }

                return ExportHelpers.ExportDataReport2(model, DateRange);
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        public bool NewExportReport3(ReportViewModel model, string DateRange)
        {
            try
            {
                model.Records = new List<ReportViewModel.Record>();

                foreach (var item in model.BpList)
                {
                    model.CardName = sql.GetData(query.GetBpName(item.CardCode), sql.GetConnection("SAP"))?.AsEnumerable()?.Select(y => y["CardFName"])?.FirstOrDefault().ToString();
                }

                return ExportHelpers.ExportDataReport3(model, DateRange);
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public string Export2(ReportViewModel model)
        {
            try
            {
                model.Records = new List<ReportViewModel.Record>();
                model.CardName = sql.GetData(query.GetBpName(model.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(y => y["CardFName"]).FirstOrDefault().ToString();
             
                return ExportHelpers.ExportData(model);
            }
            catch (Exception ex)
            {
                return "error";
            }
        }



    }
}