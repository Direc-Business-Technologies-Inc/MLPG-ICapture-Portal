using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class TankLevelMonitoringViewModel
    {
        public MeterReading MeterDetails { get; set; }
        public GasTankViewModel GasTankViewModels { get; set; }
        public List<MeterReading> MeterReadings { get; set; }
        public List<GasTankViewModel> Gastanks { get; set; }
        public class MeterReading
        {
            public int DocEntry { get; set; }
            public string Branch { get; set; }
            public string Personnel { get; set; }
            public string Method { get; set; }
            public string Status { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string DocDate { get; set; }
            public string ScannedDate { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public int LineNum { get; set; }
            public string Meter { get; set; }
            public string Pressure { get; set; }
            public string UoM { get; set; }
            public string AttachmentPath_GasMeter { get; set; }
            public string AttachmentPath_Pressure { get; set; }
            public string AttachmentPath_Acknowledgement { get; set; }
        }


        public class GasTankViewModel
        {
            public int Id { get; set; }
            public string Store { get; set; }
            public string StoreCode { get; set; }
            public string Tank { get; set; }
            public string Personnel { get; set; }
            public DateTime CheckDate { get; set; }
            public string LastCheckedDate { get; set; }
            public string CurrentLevel { get; set; }
            public string AttachmentGasTank { get; set; }
            public string AttachmentAcknowledgement { get; set; }

            public int IdAfter { get; set; }
            public string LastCheckedDateAfter { get; set; }
            public string CurrentLevelAfter { get; set; }
            public string AttachmentGasTankAfter { get; set; }
            public string AttachmentAcknowledgementAfter { get; set; }

        }
    }
}
