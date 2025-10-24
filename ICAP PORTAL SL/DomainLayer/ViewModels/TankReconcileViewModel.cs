using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class TankReconcileViewModel
    {
        public List<GasTank> Tanks { get; set; }
        public string DateRange { get; set; }
        public class GasTank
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
