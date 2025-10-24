using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class MeterReading
    {
        public int Id { get; set; }
        public string Branch { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public DateTime DocDate { get; set; }
        public DateTime ScannedDate { get; set; }
        public string Personnel { get; set; }
        public string Method { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }
}
