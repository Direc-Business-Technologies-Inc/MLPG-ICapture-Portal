using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace InfrastructureLayer.Repositories
{
    public interface IPaymentRepository
    {
        PaymentViewModel Index(string year);
        PaymentViewModel YearFilter(string year);
        string Upload(HttpPostedFileBase file, string filePath, string ServerSavePath, string extractedPath, string inputInputFileName, PaymentViewModel model);

    }
}
