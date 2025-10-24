using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Data;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Net;
using System.Web;

namespace iCapPortal.Services
{
    public class TenantFormServices : ITenantFormRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        string returnString = "";

        public TenantFormViewModel GetFiles()
        {
            var model = new TenantFormViewModel();
            model.Files = sql.GetData(query.GetUploadedForms(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new TenantFormViewModel.File
            {
                Id = Convert.ToInt32(x["Id"].ToString()),
                Name = x["Name"].ToString(),
                Description = x["Description"].ToString(),
                FileName = x["FileName"].ToString()
            }).ToList();

            return model;
        }



        public string DeleteUploadedForm(int id)
        {
            try
            {
                var docEntry = db.TenantForms.Where(x => x.Id == id).FirstOrDefault();
                db.TenantForms.Remove(docEntry);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                returnString = "error | " + ex;
            }
            return returnString;

        }


        public string Upload(HttpPostedFileBase file, string filePath, string ServerSavePath, string extractedPath, string InputFileName, TenantFormViewModel model)
        {
            try
            {

                //Checking file is available to save.  
                if (file != null)
                {
                    //Create Folders
                    DirectoryAccess.CreateDirectory(filePath);
                    DirectoryAccess.CreateDirectory(extractedPath);

                    //Save file to server folder  
                    file.SaveAs(ServerSavePath);


                    //Save to Database
                    db.TenantForms.AddOrUpdate(x => x.FileName, new DomainLayer.Models.TenantFormModel
                    {
                        Name = model.Name,
                        Description = model.Description,
                        FileName = InputFileName,
                        CreateDate = DateTime.Now
                    });
                    db.SaveChanges();
                    returnString = "";

                }
            }
            catch (Exception ex)
            {
                returnString = "error | " + ex;
            }
            return returnString;
        }




        public string DownloadForm(string path, string fileName)
        {
            try
            {
                //using (WebClient client = new WebClient())
                //{
                //    client.DownloadFile(path,
                //                        //@"\\DIREC-LAP-0107\Users\DIREC\Desktop\Template\" + 
                //                        fileName);
                //}
                byte[] fileBytes = System.IO.File.ReadAllBytes(path);

            }
            catch (Exception ex)
            {
                returnString = "error | " + ex;
            }
            return returnString;
        }


    }
}