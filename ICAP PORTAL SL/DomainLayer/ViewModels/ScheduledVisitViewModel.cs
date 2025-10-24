using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class ScheduledVisitViewModel
    {
        public SchedVisit Schedule { get; set; }

        public List<SchedVisit> SchedVisits { get; set; }
        public List<CriticalTanksViewModel> CriticalTanks { get; set; }
        public string Unsynced { get; set; }
        public string TransCount { get; set; }
        public string Synced { get; set; }
        public string ImgPressure { get; set; }
        public string ImgTemperature { get; set; }
        public string ImgMeter { get; set; }
        public string ImgAcknowledgement { get; set; }
        public class SchedVisit
        {
            public int Id { get; set; }
            public int ClgCode { get; set; }
            public string Branch { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string ScheduledDate { get; set; }
            public string DocDate { get; set; }
            public string ScannedDate { get; set; }
            public string Personnel { get; set; }
            public string Method { get; set; }
            public string Status { get; set; }
            public string UoM { get; set; }
            public string Meter { get; set; }
            public string Pressure { get; set; }
            public string ImgPressure { get; set; }
            public string ImgMeter { get; set; }
            public string ImgAcknowledgement { get; set; }
            public string ReadDate { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public string EndType { get; set; }
        }



        public class CriticalTanksViewModel
        {
            public string Serial { get; set; }
            public double Reading { get; set; }
            public string ReadDate { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public int MaxPressure { get; set; }
            public int MinPressure { get; set; }
            public bool IsCritical { get; set; }
        }
        public List<TechSchedule> TechSchedules { get; set; }
        public class TechSchedule
        {
            public string StoreCode { get; set; }

            public string Description { get; set; }
            public string SchedType { get; set; }
            public string Technician { get; set; }
            public string ForeignName { get; set; }
            public string Tenant { get; set; }
            public string CustomerGroup { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public string Serial { get; set; }
            public string SchedDate { get; set; }
            public string CreateDate { get; set; }
            public string Status { get; set; }
        }


        public List<ListOfSites> AllListOfSites { get; set; }
        public class ListOfSites
        {
            public string Branch { get; set; }
            public string Transacted { get; set; }
            public string NoOfTenants { get; set; }
            public string Consumptions { get; set; }
        }

    }
}
