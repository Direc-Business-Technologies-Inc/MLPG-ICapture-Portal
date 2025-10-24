using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class Setting
    {
        public int Id { get; set; }
        public string ClusterCode { get; set; }
        public string Title { get; set; }
        public string Value { get; set; }
        public string UserAccess { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsActive { get; set; }

    }
}
