using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface IReportRepository
    {
        ReportViewModel GetData();
        ReportViewModel MeterReadingReports();
        ReportViewModel GetLogsWithDateRange(string DateRange);
        string Export(ReportViewModel model);
        string NewExport(ReportViewModel model, string DateRange,string path);  
        string Export2(ReportViewModel model);
        bool NewExportReport2(ReportViewModel model, string DateRange);
        bool NewExportReport3(ReportViewModel model, string DateRange);
    }
}
