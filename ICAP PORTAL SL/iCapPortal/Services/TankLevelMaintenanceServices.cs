using DirecLayer;
using DomainLayer.Models;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace iCapPortal.Services
{
    public class TankLevelMaintenanceServices : ITankLevelMaintenanceRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        public GeneralData oGeneralData;
        public GeneralDataParams oGeneralParams;
        private Documents oDoc;
        private EmployeesInfo oEI;
        public GeneralService oGeneralService;
        public GeneralDataCollection oChildren;

        public CompanyService oCompanyService;
        private long lRetCode;

        public TankLevelMaintenanceViewModel GetBPs()
        {
            var model = new TankLevelMaintenanceViewModel(); 

            model.BPs = sql.GetData(query.GetBPs(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new TankLevelMaintenanceViewModel.BP
            {
                DocEntry = x["Id"].ToString(),
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString(),
                Branch = x["Store"].ToString(),
                MinPressure = x["Minimum"].ToString(),
                MaxPressure = x["Maximum"].ToString(),
            }).ToList();
            

            List<TankLevelMaintenanceViewModel.BP> Addon = new List<TankLevelMaintenanceViewModel.BP>();
            foreach (var item in model.BPs)
            {
                var x = db.TankLevelMaintenance.Where(b => b.CardCode == item.CardCode).FirstOrDefault();

                if (x == null)
                {
                    Addon.Add(new TankLevelMaintenanceViewModel.BP
                    {
                        CardCode = item.CardCode,
                        CardName = item.CardName,
                        MinPressure = "",
                        MaxPressure = ""
                    });
                }
                else
                {
                    Addon.Add(new TankLevelMaintenanceViewModel.BP
                    {
                        CardCode = item.CardCode,
                        CardName = item.CardName,
                        MinPressure = x.Minimum,
                        MaxPressure = x.Maximum
                    });
                }
            }
            //try natin to sir jotet
            model.AddonBPs = Addon;

            return model;
        }

        public string Update(TankLevelMaintenanceViewModel.BP model)
        {
            var result = string.Empty;
            try
            {
                if (sap.Login())
                {
                    //result = PostingHelpers.SBOResponse("Post", $@"EmployeesInfo", PostUser(model), "DocEntry");
                    result = UpdateLevel(model);

                    if (!result.Contains("error"))
                    {
                        return result;
                    }
                }
                return $"Error : {result}";
            }

            catch (Exception ex)
            {
                return $"Error {ex}";
            }
        }
        public string UpdateLevel(TankLevelMaintenanceViewModel.BP model)
        {
            string ret = "";
            string status = "";
            try
            {

                oCompanyService = SAPAccess.oCompany.GetCompanyService();
                oGeneralService = oCompanyService.GetGeneralService("CalibTable");

                //  GeneralData oGeneralData = new GeneralData();
                oGeneralData = oGeneralService.GetDataInterface(GeneralServiceDataInterfaces.gsGeneralData);

                oGeneralParams = oGeneralService.GetDataInterface(SAPbobsCOM.GeneralServiceDataInterfaces.gsGeneralDataParams);
                oGeneralParams.SetProperty("Code", model.CardCode);
                oGeneralData = oGeneralService.GetByParams(oGeneralParams);

                oGeneralData.SetProperty("Code", model.CardCode);
                oChildren = oGeneralData.Child("CALIBROW");
                oChildren.Item(0).SetProperty("U_T1ROTO", Convert.ToInt32(Convert.ToDecimal(model.MinPressure)));
                oChildren.Item(0).SetProperty("U_T1Liters", Convert.ToInt32(Convert.ToDecimal(model.MaxPressure)));
                oGeneralService.Update(oGeneralData);

                if (lRetCode != 0)
                {
                    status = SAPAccess.oCompany.GetLastErrorDescription();
                }
                else
                {
                    return "Posted Successfully";
                }
            }
            catch (Exception ex)
            {
                ret = $"Error: {ex.Message}";
            }
            return status = status != "" ? $"Error: {status}" : status;
        }


        public string UpdateLevelAddon(TankLevelMaintenanceViewModel.BP model)
        {

            string ret = "";
            string status = "";
            try
            {
                var data = GetBPs().AddonBPs;
                foreach(var item in data)
                {
                    var checkIfExisting = db.TankLevelMaintenance.Where(a => a.CardCode == item.CardCode).FirstOrDefault();

                    TankLevelMaintenanceModel tankLevel = new TankLevelMaintenanceModel();
                    if (checkIfExisting == null)
                    {
                        //ADD MIN/MAX TO DATABASE
                        tankLevel.CardCode = item.CardCode;
                        tankLevel.CardName = item.CardName;
                        tankLevel.CreateDate = DateTime.Now;
                        tankLevel.UpdateDate = DateTime.Now;
                        tankLevel.Minimum = model.MinPressure;
                        tankLevel.Maximum = model.MaxPressure;
                        db.TankLevelMaintenance.Add(tankLevel);
                        db.SaveChanges();
                    }
                    else
                    {
                        //UPDATE MIN/MAX TO DATABASE
                        checkIfExisting.Minimum = model.MinPressure;
                        checkIfExisting.Maximum = model.MaxPressure;
                        db.Entry(checkIfExisting).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();
                    }

                   
                }
                return "Posted Successfully";
            }
            catch (Exception ex)
            {
                ret = $"Error: {ex.Message}";
            }
            return status = status != "" ? $"Error: {status}" : status;
        }



    }
}