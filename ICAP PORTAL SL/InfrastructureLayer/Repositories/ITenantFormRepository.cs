using DomainLayer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace InfrastructureLayer.Repositories
{
    public interface ITenantFormRepository
    {
        TenantFormViewModel GetFiles();
        string DeleteUploadedForm(int id);
        //TenantFormViewModel CopyFile(TenantFormViewModel viewModel1);
        string Upload(HttpPostedFileBase file, string filePath, string ServerSavePath, string extractedPath, string inputInputFileName, TenantFormViewModel model);
        string DownloadForm(string path, string fileName);

    }
}
