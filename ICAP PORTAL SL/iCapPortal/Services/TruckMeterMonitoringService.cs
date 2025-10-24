using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace iCapPortal.Services
{
    public class TruckMeterMonitoringService : ITruckMeterMonitoringRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public TruckMeterMonitoringViewModel GetTankLogs()
        {
            TruckMeterMonitoringViewModel viewmodel = new TruckMeterMonitoringViewModel();
            viewmodel.TruckMeters = new List<TruckMeterMonitoringViewModel.TruckMeterViewModel>();


            var truckMeters = db.TruckMeters
                             .Where(x => x.Signature != null && x.Image != null)
                             .ToList()
                             .GroupBy(x => new { x.Serial, x.ReadDate.Date })
                             .Select(x => x.OrderBy(y => y.ReadDate).ToList())
                             .ToList();

            foreach (var truckMeter in truckMeters)
            {
                TruckMeterMonitoringViewModel.TruckMeterViewModel truckMeterViewModel = new TruckMeterMonitoringViewModel.TruckMeterViewModel();
                var truckMeterBefore = truckMeter.First();
                truckMeterViewModel.AttachmentAcknowledgement = $"data:image/png;base64,{Convert.ToBase64String(truckMeterBefore.Signature)}";
                truckMeterViewModel.AttachmentTruckMeter = $"data:image/png;base64,{Convert.ToBase64String(truckMeterBefore.Image)}";
                truckMeterViewModel.CurrentLevel = truckMeterBefore.Reading;
                truckMeterViewModel.LastCheckedDate = truckMeterBefore.ReadDate.ToString();
                truckMeterViewModel.CheckDate = truckMeterBefore.ReadDate;
                truckMeterViewModel.Personnel = truckMeterBefore.AssignedTechnician;
                truckMeterViewModel.Tank = truckMeterBefore.Serial;

                if (truckMeter.Count > 1)
                {
                    var truckMeterAfter = truckMeter.Last();
                    truckMeterViewModel.AttachmentAcknowledgementAfter = $"data:image/png;base64,{Convert.ToBase64String(truckMeterAfter.Signature)}";
                    truckMeterViewModel.AttachmentTruckMeterAfter = $"data:image/png;base64,{Convert.ToBase64String(truckMeterAfter.Image)}";
                    truckMeterViewModel.CurrentLevelAfter = truckMeterAfter.Reading;
                    truckMeterViewModel.IdAfter = truckMeterAfter.Id;
                    truckMeterViewModel.LastCheckedDateAfter = truckMeterAfter.ReadDate.ToString();
                    truckMeterViewModel.Consumption = Math.Abs(Convert.ToDecimal(truckMeterBefore.Reading) - Convert.ToDecimal(truckMeterAfter.Reading));
                }
                viewmodel.TruckMeters.Add(truckMeterViewModel);


            }

            foreach (var truckMeter in viewmodel.TruckMeters)
            {
                var serial = sql.GetData(query.GetSerialByWarehouse(truckMeter.Tank), sql.GetConnection("SAP"))?
                                .AsEnumerable()?
                                .Select(x => new
                                {
                                    StoreCode = x["IntrSerial"].ToString(),
                                    Store = x["WhsName"].ToString()
                                })
                                .FirstOrDefault();
                if (serial != null)
                {
                    truckMeter.Store = serial.Store;
                    truckMeter.StoreCode = serial.StoreCode;
                }
            }
            //viewmodel.truckMeters = truckMeters;

            //if (DateTime.Now.Day < 16)
            //{
            //    viewmodel.TruckMeters = viewmodel.TruckMeters.Where(x => x.CheckDate == x.CheckDate.AddMonths(-1)).ToList();
            //}
            //else
            //{
            //    viewmodel.TruckMeters = viewmodel.TruckMeters.Where(x => x.CheckDate.Month == DateTime.Now.Month).ToList();

            //}
            return viewmodel;
        }
    }
}