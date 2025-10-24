using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class MeterReadingViewModel
    {
        public MeterReading MeterDetails { get; set; }
        public string ImgMeter { get; set; }
        public string AcknowledgementMeter { get; set; }
        public string DocEntry { get; set; }
        public string PostId { get; set; }
        public string Price { get; set; }
        public string MeterValue { get; set; }
        public List<MeterReading> MeterReadings { get; set; }
        public List<MeterReading> MeterReadingsWithDocEntry { get; set; }
        public List<MeterReading> MeterReadingsWithOthers { get; set; }
        public string DateRange { get; set; }
        public class MeterReading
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
            public string ScannedDateWithTime { get; set; }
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
            public string Technician { get; set; }
            public string TenantRepresentative { get; set; }
            public string ScanDate { get; set; }
        }

        public List<FilterFields> FilterField { get; set; }
        public List<FilterFields> CustomerGroupList { get; set; }
        public List<FilterFields> BillingList { get; set; }
        public List<FilterFields> TenantList { get; set; }
        public List<FilterFields> PressureList { get; set; }

        public List<FilterFields> CustomerGroup2List { get; set; }
        public List<FilterFields> Billing2List { get; set; }
        public List<FilterFields> Tenant2List { get; set; }
        public List<FilterFields> Pressure2List { get; set; }
        public class FilterFields
        {
            public string FieldName { get; set; }
        }
    }
}
