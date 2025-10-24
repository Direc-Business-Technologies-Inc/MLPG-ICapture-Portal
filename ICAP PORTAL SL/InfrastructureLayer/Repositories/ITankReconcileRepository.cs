using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface ITankReconcileRepository
    {
        TankReconcileViewModel Index();
        TankReconcileViewModel GetLogsWithDateRange(string DateRange);

        string PostInventoryCount(TankReconcileViewModel model);

    }
}
