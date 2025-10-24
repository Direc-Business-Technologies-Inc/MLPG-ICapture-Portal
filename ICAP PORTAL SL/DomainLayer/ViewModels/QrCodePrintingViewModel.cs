using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class QrCodePrintingViewModel
    {
        public QRCode QRCodes { get; set; }
        public List<Printer> PrinterList { get; set; }
        public string PrinterName { get; set; }
        public List<QRCode> QRCodeList { get; set; }
        public List<Warehouse> WarehouseList { get; set; }
        public List<SerialData> Serials { get; set; }
        public class Printer
        {
            public string Name { get; set; }
        }
        public class QRCode
        {
            public string BranchCode { get; set; }
            public string Branch { get; set; }
            public string Personnel { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string CustomerGroup { get; set; }
            public string Tenant { get; set; }
            public string Serial { get; set; }
            public string ItemCode { get; set; }
            public string ItemName { get; set; }

        }
        
        public class Warehouse
        {
            public string WarehouseCode { get; set; }
            public string WarehouseName { get; set; }
            public string Serial { get; set; }
        }
        public class SerialData
        { 
            public string Branch { get; set; }
            public string Tenant { get; set; }
            public string Serial { get; set; }
        }
    }
}
