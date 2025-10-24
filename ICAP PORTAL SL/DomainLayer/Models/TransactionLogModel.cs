using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class TransactionLogModel
    {
        public int Id { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string Meter { get; set; }
        public string Method { get; set; }
        public string ImagePath { get; set; }
        public string AcknowledgementImagePath { get; set; }
        public string ItemCode { get; set; }
        public string ReadingType { get; set; }
        public string AssignedTechnician { get; set; }
        public string ReadDate { get; set; }
        public int EmpId { get; set; }
        public bool IssSuccess { get; set; }
        public string DocEntry { get; set; }
        public string Message { get; set; }
        public string Signature { get; set; }
        public string Image { get; set; }

        public string Remarks { get; set; }

        ////added new field change req -epi
        public string Status { get; set; }
        public string Technician { get; set; }
        public string TenantRep { get; set; }
        public DateTime ScanDate { get; set; }
        public DateTime CreateDate { get; set; }

    }
}
