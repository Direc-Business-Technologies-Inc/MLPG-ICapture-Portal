using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class TankLevelMaintenanceAddonViewModel
    {
        public List<BP> BPs { get; set; }


        public class BP
        {
            public int Id { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string Minimum { get; set; }
            public string Maximum { get; set; }
        }
    }
}
