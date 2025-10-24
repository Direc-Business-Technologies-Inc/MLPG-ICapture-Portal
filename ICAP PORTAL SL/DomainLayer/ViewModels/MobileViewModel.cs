using System;
using System.Collections.Generic;
using System.Drawing;

namespace DomainLayer.ViewModels
{
    public class MobileViewModel
    {

        public class UserViewModel
        {
            public int Id { get; set; }
            public int EmpId { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string iCAPuser { get; set; }
            public string isActive { get; set; }

            public bool ToSync { get; set; }
        }

        public class BPViewModel
        {
            public string CardCode { get; set; }
            public string CardName { get; set; }
        }

        public class StoreViewModel
        {
            public string StoreCode { get; set; }
            public string StoreName { get; set; }
        }

        public class MarketingDocumentViewModel
        {
            public int Id { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string ReadingType { get; set; }
            public string ScannedDate { get; set; }

            public string Serial { get; set; }
            public string Method { get; set; }
            public string Remarks { get; set; }
            public string FileName { get; set; }
            public string FilePath { get; set; }
            public string AssignedTechnician { get; set; }

            //Added new Field
            public string Status { get; set; }
            public string Technician { get; set; }
            public string TenantRep { get; set; }
            public DateTime ScanDate { get; set; }

            public int EmpId { get; set; }
            public List<MarketingDocumentRowViewModel> Rows { get; set; }

        }

        public class MarketingDocumentRowViewModel
        {
            public string RefNo { get; set; }
            public string ItemCode { get; set; }
            public double Price { get; set; }
            public double Quantity { get; set; }
            public double InventoryQuantity { get; set; }
            public double LineTotal { get; set; }
            public string Meter { get; set; }
            public string Warehouse { get; set; }
            public string Tenant { get; set; }
            public string Serial { get; set; }

            public string ScannedDate { get; set; }
            public string Method { get; set; }
            public string Project { get; set; }
            public string BusinessUnit { get; set; }
            public string Department { get; set; }
            public byte[] ImageArray { get; set; }
            public byte[] SignatureImageArray { get; set; }
            public Image Image { get; set; }
            public Image SignatureImage { get; set; }
            public string ImagePath { get; set; }
            public string AcknowledgeImagePath { get; set; }
            public string FileName { get; set; }
            public string AcknowledgeFileName { get; set; }
            public string Uom { get; set; }
            public int UomEntry { get; set; }


            public string AssignedTechnician { get; set; }
            public string U_Consumption { get; set; }
            public string U_CustomerGroup { get; set; }

            public string OcrCode { get; set; }
            public string OcrCode2 { get; set; }
            public string U_Previous { get; set; }
            public string U_Present { get; set; }

            public string U_ScannedDate { get; set; }
            public string U_API_Vendor { get; set; }
            public string U_ICAP { get; set; }
            public string U_Serial { get; set; }
            public string U_BillingUoM { get; set; }
            public string U_Technician { get; set; }
            public string U_TenantRepresentative { get; set; }
            public string U_SiteStatus { get; set; }
            public string U_PressureType { get; set; }
            public string WarehouseName { get; set; }

            public string WarehouseCode { get; set; }
        }

        public class TransactionLogViewModel
        {
            public int Id { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string Meter { get; set; }
            public string Method { get; set; }
            public string ReadDate { get; set; }
            public string ReadingType { get; set; }
            public int EmpId { get; set; }
            public bool IssSuccess { get; set; }
            public string DocEntry { get; set; }
            public string Message { get; set; }
        }

        public class UploadViewModel
        {
            public byte[] Image { get; set; }
            public byte[] Signature { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string PreviousReading { get; set; }
            public string MeterReading { get; set; }
            public string ReadDate { get; set; }
            public bool IsSync { get; set; }
            public string AssignedTechnician { get; set; }
            public string Method { get; set; } // OCR or Manual
            public int EmpId { get; set; }
            public int UploadId { get; set; }
        }

        public class ReturnMessageViewModel
        {
            public int Id { get; set; }
            public string Message { get; set; }

        }

        public class UploadDataViewModel
        {
            public ReturnMessageViewModel UserReturnMessage { get; set; }
            public List<ReturnMessageViewModel> UploadReturnMessages { get; set; }
            public List<ReturnMessageViewModel> TankReturnMessages { get; set; }

        }

        public class SerialConversionViewModel
        {
            public string ItemCode { get; set; }
            public string ItemName { get; set; }
            public double AltQty { get; set; }
            public string BillingUom { get; set; }
            public double BaseQty { get; set; }
            public string BaseUom { get; set; }
            public string SerialNumber { get; set; }
            public string Project { get; set; }
            public string BusinessUnit { get; set; }
            public string Department { get; set; }
            public string Warehouse { get; set; }
            public string InventoryUom { get; set; }
            public int UomEntry { get; set; }
            public double Quantity { get; set; }
        }

        public class ActivitiesViewModel
        {
            public List<ActivityViewModel> Gasmeter { get; set; }
            public List<ActivityViewModel> Gastank { get; set; }

            public List<ActivityViewModel> TenantList { get; set; }
        }

        public class ActivityViewModel
        {
            public string StoreCode { get; set; }
            public string Serial { get; set; }
            public string CustomerGroup { get; set; }
            public string TenantName { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public int EmpId { get; set; }
            public string EndType { get; set; }
            public string SchedType { get; set; }
            public string WhsCode { get; set; }
            public string TankNo { get; set; }
            public string TankSerial { get; set; }
            public string TankName { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public int DayOfMonth { get; set; }
            public int ActId { get; set; }
            public int Id { get; set; }

        }

        public class GasTankViewModel
        {
            public int Id { get; set; }
            public byte[] Image { get; set; }
            public byte[] Signature { get; set; }
            public string Serial { get; set; }
            public string Reading { get; set; }
            public string Remarks { get; set; }
            public string Tenant { get; set; }
            public DateTime ReadDate { get; set; }
            public bool ToSync { get; set; }
            public string AssignedTechnician { get; set; }
            public string Store { get; set; }
            //public string Method { get; set; } // OCR or Manual
            public int EmpId { get; set; }
            public string ImagePath { get; set; }
            public string AcknowledgeImagePath { get; set; }

            public static implicit operator string(GasTankViewModel v)
            {
                throw new NotImplementedException();
            }
        }

        public class SyncTransactionLogsViewModel
        {
            public List<GasTankViewModel> GastankLogs { get; set; }
            public List<TransactionLogViewModel> GasMeterLogs { get; set; }
            public List<TruckMeterViewModel> TruckMeterLogs { get; set; }
        }
        public class TruckMeterViewModel
        {
            public int Id { get; set; }
            public byte[] Image { get; set; }
            public byte[] ImageTruck { get; set; }
            public byte[] Signature { get; set; }
            public string Serial { get; set; }
            public string TankQRCode { get; set; }
            public string Supplier { get; set; }
            public string DrNumber { get; set; }
            public string Reading { get; set; }
            public string TruckReading { get; set; }
            public string Tank { get; set; }
            public DateTime ReadDate { get; set; }
            public bool ToSync { get; set; }
            public string AssignedTechnician { get; set; }
            public int EmpId { get; set; }
            public string ImagePath { get; set; }
            public string AcknowledgeImagePath { get; set; }
        }
    }
}
