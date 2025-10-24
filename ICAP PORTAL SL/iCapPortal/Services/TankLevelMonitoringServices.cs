using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace iCapPortal.Services
{
    public class TankLevelMonitoringServices : ITankLevelMonitoringRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        public TankLevelMonitoringViewModel GetLogs()
        {
            var model = new TankLevelMonitoringViewModel();

            var dateFrom = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
            var dateTo = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");

            //model.MeterReadings = sql.GetData(query.GetSchedVisits(), sql.GetConnection("ICapWeb")).
            model.MeterReadings = sql.GetData(query.GetMeterReadingSAP(dateFrom, dateTo), sql.GetConnection("SAP")).
                AsEnumerable().Select(x => new TankLevelMonitoringViewModel.MeterReading
                {
                    DocEntry = Convert.ToInt32(x["Id"].ToString()),
                    Branch = x["Branch"].ToString(),
                    CardCode = x["CardCode"].ToString(),
                    CardName = x["CardName"].ToString(),
                    Status = x["Status"].ToString(),
                    Personnel = x["Personnel"].ToString(),
                    ScannedDate = x["ScheduledDate"].ToString(),
                    Method = x["Method"].ToString(),
                    Meter = x["Meter"].ToString(),
                    UoM = x["UoM"].ToString(),
                    //ImgAcknowledgement = x["Acknowledgement"].ToString(),
                    //ImgMeter = x["Meter"].ToString(),
                    //ImgPressure = x["Pressure"].ToString(),
                    //ImgTemperature = x["Temperature"].ToString(),
                }).ToList();

            return model;
        }

        public TankLevelMonitoringViewModel GetTankLogs()
        {
            TankLevelMonitoringViewModel viewmodel = new TankLevelMonitoringViewModel();
            viewmodel.Gastanks = new List<TankLevelMonitoringViewModel.GasTankViewModel>();
            //var gastanks = db.GasTanks
            //                 .ToList()
            //                 .Where(x => x.Signature != null && x.Image != null)
            //                 .Select(x => new TankLevelMonitoringViewModel.GasTankViewModel
            //                 {
            //                     AttachmentAcknowledgement = $"data:image/png;base64,{Convert.ToBase64String(x.Signature)}",
            //                     AttachmentGasTank =$"data:image/png;base64,{Convert.ToBase64String(x.Image)}",
            //                     CurrentLevel = x.Reading,
            //                     LastCheckedDate = x.ReadDate.ToString(),
            //                     Id = x.Id,
            //                     Personnel = x.AssignedTechnician,
            //                     Tank = x.Serial
            //                 })
            //                 .ToList();

        

            var gastanks = db.GasTanks
                             .Where(x => x.Signature != null && x.Image != null)
                             .ToList()
                             .GroupBy(x => new { x.Serial, x.ReadDate.Date })
                             .Select(x => x.OrderBy(y => y.ReadDate).ToList())
                             .ToList();

            foreach (var gastank in gastanks)
            {
                TankLevelMonitoringViewModel.GasTankViewModel gasTankViewModel = new TankLevelMonitoringViewModel.GasTankViewModel();
                var gastankBefore = gastank.First();
                //gasTankViewModel.AttachmentAcknowledgement = $"data:image/png;base64,{Convert.ToBase64String(gastankBefore.Signature)}";
                //gasTankViewModel.AttachmentGasTank = $"data:image/png;base64,{Convert.ToBase64String(gastankBefore.Image)}";
                gasTankViewModel.CurrentLevel = gastankBefore.Reading;
                gasTankViewModel.LastCheckedDate = gastankBefore.ReadDate.ToString();
                gasTankViewModel.CheckDate = gastankBefore.ReadDate;
                gasTankViewModel.Personnel = gastankBefore.AssignedTechnician;
                gasTankViewModel.Tank = gastankBefore.Serial;

                if (gastank.Count > 1)
                {
                    var gastankAfter = gastank.Last();
                    //gasTankViewModel.AttachmentAcknowledgementAfter = $"data:image/png;base64,{Convert.ToBase64String(gastankAfter.Signature)}";
                    //gasTankViewModel.AttachmentGasTankAfter = $"data:image/png;base64,{Convert.ToBase64String(gastankAfter.Image)}";
                    gasTankViewModel.CurrentLevelAfter = gastankAfter.Reading;
                    gasTankViewModel.IdAfter = gastankAfter.Id;
                    gasTankViewModel.LastCheckedDateAfter = gastankAfter.ReadDate.ToString();
                    
                }

                viewmodel.Gastanks.Add(gasTankViewModel);
            }

            foreach (var gastank in viewmodel.Gastanks)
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
            //    viewmodel.Gastanks = viewmodel.Gastanks.Where(x => x.CheckDate == x.CheckDate.AddMonths(-1)).ToList();
            //}
            //else
            //{
            //    viewmodel.Gastanks = viewmodel.Gastanks.Where(x => x.CheckDate.Month == DateTime.Now.Month).ToList();

            //}
            return viewmodel;
        }
    }
}