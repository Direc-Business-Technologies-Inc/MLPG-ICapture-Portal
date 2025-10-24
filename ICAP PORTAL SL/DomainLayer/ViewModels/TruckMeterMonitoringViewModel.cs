using System;
using System.Collections.Generic;

namespace DomainLayer.ViewModels
{
    public class TruckMeterMonitoringViewModel
    {
        public List<TruckMeterViewModel> TruckMeters { get; set; }
        public class TruckMeterViewModel
        {
            public int Id { get; set; }
            public string Store { get; set; }
            public string StoreCode { get; set; }
            public string Tank { get; set; }
            public string Personnel { get; set; }
            public DateTime CheckDate { get; set; }
            public string LastCheckedDate { get; set; }
            public string CurrentLevel { get; set; }
            public string AttachmentTruckMeter { get; set; }
            public string AttachmentAcknowledgement { get; set; }

            public int IdAfter { get; set; }
            public string LastCheckedDateAfter { get; set; }
            public string CurrentLevelAfter { get; set; }
            public string AttachmentTruckMeterAfter { get; set; }
            public string AttachmentAcknowledgementAfter { get; set; }
            public decimal Consumption { get; set; }
        }
    }
}
