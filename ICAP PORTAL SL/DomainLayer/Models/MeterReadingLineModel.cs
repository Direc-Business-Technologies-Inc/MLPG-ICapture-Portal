using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class MeterReadingLine
    {
        public int Id { get; set; }
        public int DocEntry { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public int LineNum { get; set; }
        public string Meter { get; set; }
        public string Pressure { get; set; }
        public string AttachmentPath_GasMeter { get; set; }
        public string AttachmentPath_Pressure { get; set; }
        public string AttachmentPath_Acknowledgement { get; set; }
    }
}
