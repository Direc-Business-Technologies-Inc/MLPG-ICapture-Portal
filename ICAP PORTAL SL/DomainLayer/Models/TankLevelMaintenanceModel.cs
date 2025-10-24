using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Models
{
    public class TankLevelMaintenanceModel
    { 
        public int Id { get; set; }
        public string CardCode { get; set; }
        public string CardName { get; set; }
        public string Minimum { get; set; }
        public string Maximum { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; } 
    }
}
