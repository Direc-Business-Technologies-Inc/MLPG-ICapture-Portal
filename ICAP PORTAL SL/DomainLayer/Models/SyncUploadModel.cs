using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class SyncUploadModel
    {
        public int Id { get; set; }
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
        public string Remarks { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsActive { get; set; }
        public string ImagePath { get; set; }
        public string AcknowledgeImagePath { get; set; }

    }
}
