using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface IMeterReadingRepository
    {
        MeterReadingViewModel GetMeterReadingLogs();
        MeterReadingViewModel GetLogs();

        byte[] DataExport(string arr);
        string Printxs(List<MeterReadingViewModel> arr, string path);
        MeterReadingViewModel MeterReadings();
        MeterReadingViewModel MeterReadingsOthers();
        MeterReadingViewModel MeterReadingsPosted();
        MeterReadingViewModel GetLogsx(string CardCode);
        MeterReadingViewModel GetMeterReadingDetails(string id);
        MeterReadingViewModel GetMeterReadingDetailsSign(string id);
        MeterReadingViewModel GetLogsWithDateRange(string dateFrom, string dateTo);
        MeterReadingViewModel GetMeterReadingDetails(MeterReadingViewModel model);
        string GetIdForPosting(List<MeterReadingViewModel> arr, string Price);
        string UpdateMeter(MeterReadingViewModel model);
        MeterReadingViewModel FilterMeterReading(string asofdate, string branch, string tenant, string pressure);
        MeterReadingViewModel FilterMeterDocEntry(string asofdate, string branch, string tenant, string pressure);
        MeterReadingViewModel FilterField(string asofdate, string basefield, string basevalue, string filterfield);
        MeterReadingViewModel FilterField2(string asofdate, string basefield, string basevalue, string filterfield);
    }
}
