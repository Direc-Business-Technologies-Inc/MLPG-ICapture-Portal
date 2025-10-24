using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class TankLevelMaintenanceViewModel
    {
        public List<BP> BPs { get; set; }
        public List<BP> AddonBPs { get; set; }
        public BP BPDetails { get; set; }

        public class BP
        {
            public string DocEntry { get; set; }
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string Branch { get; set; }
            public string MaxPressure { get; set; }
            public string MinPressure { get; set; }
            public string DateAdjusted { get; set; }
            public string LineNum { get; set; }
        }
    }
}
