using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface IHomeRepository
    {
        ScheduledVisitViewModel GetLogs();
        ScheduledVisitViewModel GetAllSites();
        ScheduledVisitViewModel GetCriticalTankss();

        ScheduledVisitViewModel TechSchedules();
        ScheduledVisitViewModel GetReference(string id);
        ScheduledVisitViewModel GetSchedules(string SchedType, string Status);
        ScheduledVisitViewModel ResetSchedules();

    }
}
