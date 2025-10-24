using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class PaymentAttachmentModel
    {
        public int ID { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string FileName { get; set; }
        public string Remarks { get; set; }


        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
