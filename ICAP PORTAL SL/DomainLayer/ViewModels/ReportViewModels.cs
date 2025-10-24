using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class ReportViewModel
    {
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public List<Bp> BpList { get; set; }
        public Bp BpDetails { get; set; }
        public string DateRange { get; set; }

        public string Id { get; set; }
        public string DocEntry { get; set; }
        public string DocNum { get; set; }
        public string Branch { get; set; }
        public string Personnel { get; set; }
        public string EmpId { get; set; }
        public string Method { get; set; }
        public string Status { get; set; }
        public string CustomerGroup { get; set; }
        public string DocDate { get; set; }
        public string ScannedDate { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public int LineNum { get; set; }
        public string Meter { get; set; }
        public string Pressure { get; set; }
        public string UoM { get; set; }
        public string Remarks { get; set; }
        public string AttachmentPath_GasMeter { get; set; }
        public string AttachmentPath_Pressure { get; set; }
        public string AttachmentPath_Acknowledgement { get; set; }
        public string DocStatus { get; set; }
        public string Tenant { get; set; }
        public string ReatingType { get; set; }
        public string Serial { get; set; }

        public List<MeterReadingReports> MeterReadingReportss { get; set; }

        public class MeterReadingReports
        {
            public string Id { get; set; }
            public string DocEntry { get; set; }
            public string DocNum { get; set; }
            public string Branch { get; set; }
            public string Personnel { get; set; }
            public string EmpId { get; set; }
            public string Method { get; set; }
            public string Status { get; set; }
            public string CardCode { get; set; }
            public string CustomerGroup { get; set; }
            public string CardName { get; set; }
            public string DocDate { get; set; }
            public string ScannedDate { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public int LineNum { get; set; }
            public string Meter { get; set; }
            public string Pressure { get; set; }
            public string UoM { get; set; }
            public string Remarks { get; set; }
            public string AttachmentPath_GasMeter { get; set; }
            public string AttachmentPath_Pressure { get; set; }
            public string AttachmentPath_Acknowledgement { get; set; }
            public string DocStatus { get; set; }
            public string Tenant { get; set; }
            public string BillingCode { get; set; }
            public string ReatingType { get; set; }
            public string Serial { get; set; }

            public string Store { get; set; }
            public string ConvertionFactor { get; set; }
            public string InventoryUom { get; set; }
            public string BillingUom { get; set; }
            public string U_Method { get; set; }
            public string U_Present { get; set; }
            public string U_Previous { get; set; }
            public string U_Consumption { get; set; }
            public string WhsCode { get; set; }
            public string TankMeterSerial { get; set; }
            public string Schedule_Day { get; set; }
            public string TankLevelReadDate { get; set; }
            public string Reading { get; set; }
            public string ScanDate { get; set; }
            public string Technician { get; set; }
            public string TenantRepresentative { get; set; }
            public string SiteStatus { get; set; }
        }



        public class Bp
        {
            public string CardCode { get; set; }
            public string CardName { get; set; }
        }

        public List<Record> Records { get; set; }
        public class Record
        {
            public string ReadDate { get; set; }
            public string Personnel { get; set; }
            public string Tank1Percent { get; set; }
            public string Tank1SubTotal { get; set; }
            public string Tank1Kg { get; set; }
            public string Tank2Percent { get; set; }
            public string Tank2SubTotal { get; set; }
            public string Tank2Kg { get; set; }
            public string Consumption { get; set; }
            public string Total { get; set; }
        }


    }
}
