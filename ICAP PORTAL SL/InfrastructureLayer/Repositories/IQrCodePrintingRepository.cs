using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public interface IQrCodePrintingRepository
    {
        QrCodePrintingViewModel GetBPs();
        string Printx(QrCodePrintingViewModel model, string Printer);
        string PrintWarehouse(QrCodePrintingViewModel model);
    }
}
