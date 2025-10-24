using DirecLayer;
using DomainLayer.Models;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace iCapPortal.Services
{
    public class TankReconcileServices : ITankReconcileRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        private string result = "";
        public CompanyService oCS;

        public TankReconcileViewModel Index()
        {
            var model = new TankReconcileViewModel();
            model.Tanks = new List<TankReconcileViewModel.GasTank>();
            var dateFrom = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
            var dateTo = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");

            var now = DateTime.Now;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
            var lastDay = new DateTime(now.Year, now.Month, DaysInMonth);

            var gastanks = db.GasTanks
                          .ToList()
                          .Where(x => x.ReadDate.Date >= startOfMonth.Date && x.ReadDate.Date <= lastDay.Date && !x.ToSync)
                          .GroupBy(x => x.Serial)
                          .Select(x => x.OrderBy(y => y.ReadDate).ToList())
                          .ToList();
            //model.Tanks = sql.GetData(query.GetGasTanks(lastDay.ToString()), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new TankReconcileViewModel.Tank
            //{
            //    Id = Convert.ToInt32(x["Id"].ToString()),
            //    Serial = x["Tank"].ToString(),
            //    CurrentLevel = x["CurrentLevel"].ToString(),
            //    LastCheckedDate = x["LastCheckedDate"].ToString(),
            //    Personnel = x["Personnel"].ToString(),
            //}).ToList();
            foreach (var gastank in gastanks)
            {
                TankReconcileViewModel.GasTank gasTankViewModel = new TankReconcileViewModel.GasTank();
                var gastankBefore = gastank.First();
                gasTankViewModel.AttachmentAcknowledgement = $"data:image/png;base64,{Convert.ToBase64String(gastankBefore.Signature)}";
                gasTankViewModel.AttachmentGasTank = $"data:image/png;base64,{Convert.ToBase64String(gastankBefore.Image)}";
                gasTankViewModel.CurrentLevel = gastankBefore.Reading;
                gasTankViewModel.LastCheckedDate = gastankBefore.ReadDate.ToString();
                gasTankViewModel.CheckDate = gastankBefore.ReadDate;
                gasTankViewModel.Personnel = gastankBefore.AssignedTechnician;
                gasTankViewModel.Tank = gastankBefore.Serial;
                gasTankViewModel.Id = gastankBefore.Id;

                if (gastank.Count > 1)
                {
                    var gastankAfter = gastank.Last();
                    gasTankViewModel.AttachmentAcknowledgementAfter = $"data:image/png;base64,{Convert.ToBase64String(gastankAfter.Signature)}";
                    gasTankViewModel.AttachmentGasTankAfter = $"data:image/png;base64,{Convert.ToBase64String(gastankAfter.Image)}";
                    gasTankViewModel.CurrentLevelAfter = gastankAfter.Reading;
                    gasTankViewModel.IdAfter = gastankAfter.Id;
                    gasTankViewModel.LastCheckedDateAfter = gastankAfter.ReadDate.ToString();

                }

                model.Tanks.Add(gasTankViewModel);
            }

            foreach (var gastank in model.Tanks)
            {

                var serial = sql.GetData(query.GetSerialByWarehouse(gastank.Tank), sql.GetConnection("SAP"))?
                                .AsEnumerable()?
                                .Select(x => new
                                {
                                    StoreCode = x["IntrSerial"].ToString(),
                                    Store = x["WhsName"].ToString()
                                })
                                .FirstOrDefault();
                if (serial != null)
                {
                    gastank.Store = serial.Store;
                    gastank.StoreCode = serial.StoreCode;
                }
            }
            //viewmodel.Gastanks = gastanks;

            //if (DateTime.Now.Day < 16)
            //{
            //    model.Tanks = model.Tanks.Where(x => x.CheckDate == x.CheckDate.AddMonths(-1)).ToList();
            //}
            //else
            //{
            //    model.Tanks = model.Tanks.Where(x => x.CheckDate.Month == DateTime.Now.Month).ToList();

            //}
            return model;
        }




        public TankReconcileViewModel GetLogsWithDateRange(string DateRange)
        {
            var model = new TankReconcileViewModel();
            model.Tanks = new List<TankReconcileViewModel.GasTank>();
            if (!String.IsNullOrEmpty(DateRange))
            {
                var date = DateRange.Split('-');
                var dateFrom = date[0].Trim().ToString();
                var dateTo = date[1].Trim().ToString();
                var dateTimeFrom = Convert.ToDateTime(dateFrom);
                var datetimeTo = Convert.ToDateTime(dateTo);
                //var now = Convert.ToDateTime(dateTo);
                //var startOfMonth = new DateTime(now.Year, now.Month, 1);
                //var DaysInMonth = DateTime.DaysInMonth(now.Year, now.Month);
                //var lastDay = new DateTime(now.Year, now.Month, DaysInMonth);

                //model.MeterReadings = sql.GetData(query.GetSchedVisits(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new MeterReadingViewModel.MeterReading
                //model.Tanks = sql.GetData(query.GetGasTanks(dateTo), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new TankReconcileViewModel.Tank
                //{
                //    Id = Convert.ToInt32(x["Id"].ToString()),
                //    Serial = x["Tank"].ToString(),
                //    CurrentLevel = x["CurrentLevel"].ToString(),
                //    LastCheckedDate = x["LastCheckedDate"].ToString(),
                //    Personnel = x["Personnel"].ToString(),
                //}).ToList();

                var gastanks = db.GasTanks
                   .ToList()
                   .Where(x => x.ReadDate.Date >= dateTimeFrom.Date && x.ReadDate.Date <= datetimeTo.Date && !x.ToSync)
                   .GroupBy(x => x.Serial)
                   .Select(x => x.OrderBy(y => y.ReadDate).ToList())
                   .ToList();

                foreach (var gastank in gastanks)
                {
                    TankReconcileViewModel.GasTank gasTankViewModel = new TankReconcileViewModel.GasTank();
                    var gastankBefore = gastank.First();
                    gasTankViewModel.AttachmentAcknowledgement = $"data:image/png;base64,{Convert.ToBase64String(gastankBefore.Signature)}";
                    gasTankViewModel.AttachmentGasTank = $"data:image/png;base64,{Convert.ToBase64String(gastankBefore.Image)}";
                    gasTankViewModel.CurrentLevel = gastankBefore.Reading;
                    gasTankViewModel.LastCheckedDate = gastankBefore.ReadDate.ToString();
                    gasTankViewModel.CheckDate = gastankBefore.ReadDate;
                    gasTankViewModel.Personnel = gastankBefore.AssignedTechnician;
                    gasTankViewModel.Tank = gastankBefore.Serial;

                    if (gastank.Count > 1)
                    {
                        var gastankAfter = gastank.Last();
                        gasTankViewModel.AttachmentAcknowledgementAfter = $"data:image/png;base64,{Convert.ToBase64String(gastankAfter.Signature)}";
                        gasTankViewModel.AttachmentGasTankAfter = $"data:image/png;base64,{Convert.ToBase64String(gastankAfter.Image)}";
                        gasTankViewModel.CurrentLevelAfter = gastankAfter.Reading;
                        gasTankViewModel.IdAfter = gastankAfter.Id;
                        gasTankViewModel.LastCheckedDateAfter = gastankAfter.ReadDate.ToString();

                    }

                    model.Tanks.Add(gasTankViewModel);
                }

                foreach (var gastank in model.Tanks)
                {
                    var serial = sql.GetData(query.GetSerialByWarehouse(gastank.Tank), sql.GetConnection("SAP"))?
                                    .AsEnumerable()?
                                    .Select(x => new
                                    {
                                        StoreCode = x["IntrSerial"].ToString(),
                                        Store = x["WhsName"].ToString()
                                    })
                                    .FirstOrDefault();
                    if (serial != null)
                    {
                        gastank.Store = serial.Store;
                        gastank.StoreCode = serial.StoreCode;
                    }
                }
                //viewmodel.Gastanks = gastanks;

                //if (DateTime.Now.Day < 16)
                //{
                //    model.Tanks = model.Tanks.Where(x => x.CheckDate == x.CheckDate.AddMonths(-1)).ToList();
                //}
                //else
                //{
                //    model.Tanks = model.Tanks.Where(x => x.CheckDate.Month == DateTime.Now.Month).ToList();

                //}

            }
            return model;
        }




        public string PostInventoryCount(TankReconcileViewModel model)
        {
            try
            {
                oCS = SAPAccess.oCompany.GetCompanyService();
                InventoryCountingsService oICS = oCS.GetBusinessService(ServiceTypes.InventoryCountingsService);
                InventoryCounting oIC = oICS.GetDataInterface(InventoryCountingsServiceDataInterfaces.icsInventoryCounting);

                oIC.CountDate = Convert.ToDateTime(model.Tanks.Select(v => v.LastCheckedDate).FirstOrDefault());
                oIC.CountingType = CountingTypeEnum.ctSingleCounter;
                oIC.SingleCounterType = CounterTypeEnum.ctEmployee;
                oIC.SingleCounterID = 12;
                //oIC.CountTime = DateTime.Now;
                oIC.Remarks = $@"Posted by ICapture Website {DateTime.Now}";


                InventoryCountingLines oICLS = oIC.InventoryCountingLines;

                var distinctTanks = model.Tanks.GroupBy(x => x.Tank).Select(x => x.FirstOrDefault());
                foreach (var item in distinctTanks)
                {
                    var whs = sql.GetData(query.GetWarehouseBySerial(item.Tank), sql.GetConnection("SAP")).AsEnumerable()?.Select(x => new
                    {
                        WhsCode = x["WhsCode"].ToString()
                    }).FirstOrDefault();
                    string whscode = whs is null ? item.Tank : whs.WhsCode;
                    var _liters = sql.GetData(query.GetTankLiters(/*whscode*/"40010021", item.CurrentLevel),
                      sql.GetConnection("SAP")).AsEnumerable() is null ? "0" : sql.GetData(query.GetTankLiters(/*whscode*/"40010021", item.CurrentLevel),
                      sql.GetConnection("SAP")).AsEnumerable().Select(y => y["Liters"]).FirstOrDefault();

                   
                    string itemcode = AppConfig.AppSettings("GasMeterCode");
                    string uomCode = AppConfig.AppSettings("GasMeterUOMCode");
                    double counted = Convert.ToDouble(_liters);

                    InventoryCountingLines oICL = oIC.InventoryCountingLines;
                    InventoryCountingLine line = oICL.Add();
                    
                    if(sql.GetData(query.CheckIfBinActivated(whscode), sql.GetConnection("SAP")).Rows.Count != 0)
                    {
                        line.BinEntry = Convert.ToInt32(sql.GetData(query.GetBinEntry(whscode), sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString());
                    }
                    line.ItemCode = itemcode;
                    line.CountedQuantity = counted;
                    line.WarehouseCode = whscode;
                    line.Counted = BoYesNoEnum.tYES;
                    line.UoMCode = uomCode;
                }

                InventoryCountingParams oICP = oICS.Add(oIC);

                GasTankModel tankLevel = new GasTankModel();
                foreach (var item in distinctTanks)
                {
                    var checkIfExisting = db.GasTanks.Where(a => a.Id == item.Id).FirstOrDefault();
                    if (checkIfExisting != null)
                    {
                        checkIfExisting.ToSync = true;
                        db.Entry(checkIfExisting).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                result = $"Error: {ex.Message}";
            }
            return result = result != "" ? $"Error: {result}" : result;
        }










    }
}