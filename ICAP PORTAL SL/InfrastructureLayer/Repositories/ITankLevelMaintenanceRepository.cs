using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface ITankLevelMaintenanceRepository
    {
        TankLevelMaintenanceViewModel GetBPs();
        string Update(TankLevelMaintenanceViewModel.BP model);
        string UpdateLevelAddon(TankLevelMaintenanceViewModel.BP model); 
    }
}
