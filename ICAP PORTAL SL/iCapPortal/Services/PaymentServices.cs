using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;

namespace iCapPortal.Services
{
    public class PaymentServices : IPaymentRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        private string result = "";

        public PaymentViewModel Index(string year)
        {
            var model = new PaymentViewModel();

            model.Payments = sql.GetData(query.GetMonths(year), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new PaymentViewModel.Payment
            {
                ID = Convert.ToInt32(x["Id"].ToString()),
                Month = x["Months"].ToString(),
                FileName = x["FileName"].ToString(),
                Remarks = x["Remarks"].ToString(),
            }).ToList();
            model.Year = year;

            return model;
        }

        public PaymentViewModel YearFilter(string year)
        {
            var model = new PaymentViewModel();
            model.Payments = sql.GetData(query.GetMonths(year), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new PaymentViewModel.Payment
            {
                ID = Convert.ToInt32(x["Id"].ToString()),
                Month = x["Months"].ToString(),
                FileName = x["FileName"].ToString(),
                Remarks = x["Remarks"].ToString(),
            }).ToList();

            return model;
        }


        public string Upload(HttpPostedFileBase file, string filePath, string ServerSavePath, string extractedPath, string InputFileName, PaymentViewModel model)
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
                    db.PaymentAttachment.AddOrUpdate(r => new { r.Month, r.Year }, new DomainLayer.Models.PaymentAttachmentModel
                    {
                        Month = model.Month,
                        FileName = InputFileName,
                        Remarks = model.Remarks,
                        Year = model.Year,
                        CreateDate = DateTime.Now
                    });
                    db.SaveChanges();
                    result = "";

                }
            }
            catch (Exception ex)
            {
                result = "error | " + ex;
            }
            return result;
        }




    }
}