using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DomainLayer.ViewModels
{
    public class PaymentViewModel
    {
        public List<Payment> Payments { get; set; }
        public int ID { get; set; }
        public string Month { get; set; }
        [Required]
        public string FileName { get; set; }
        [Required]
        public string Remarks { get; set; }
        [Required]
        public HttpPostedFileBase[] UploadedFile { get; set; }

        [Required]
        public string Year { get; set; }
        public class Payment
        {
            public int ID { get; set; }
            public string Month { get; set; }
            public string FileName { get; set; }
            public string Remarks { get; set; }
            public HttpPostedFileBase[] UploadedFile { get; set; }
        }


    }
}
