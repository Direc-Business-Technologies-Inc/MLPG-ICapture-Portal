using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DomainLayer.ViewModels
{
    public class TenantFormViewModel
    {
        public List<File> Files { get; set; }

        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        //public string FileName { get; set; }
        public HttpPostedFileBase[] UploadedFile { get; set; }


        public class File
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string FileName { get; set; }
            public HttpPostedFileBase[] UploadedFile { get; set; }
        }

    }
}

