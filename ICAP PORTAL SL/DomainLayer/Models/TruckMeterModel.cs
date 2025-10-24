using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class TruckMeterModel
    {
        public int Id { get; set; }
        public byte[] Image { get; set; }
        public byte[] Signature { get; set; }
        public string Serial { get; set; }
        public string Supplier { get; set; }
        public string DrNumber { get; set; }
        public string Reading { get; set; }
        public DateTime ReadDate { get; set; }
        public bool ToSync { get; set; }
        public string AssignedTechnician { get; set; }
        public int EmpId { get; set; }

        public string Remarks { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public byte[] TruckImage { get; set; }
        public string TruckReading { get; set; }
        public string Tank { get; set; }
        public string ImagePath { get; set; }
        public string AcknowledgeImagePath { get; set; }
    }
}
