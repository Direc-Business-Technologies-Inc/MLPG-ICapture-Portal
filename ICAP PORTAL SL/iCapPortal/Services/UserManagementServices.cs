using DirecLayer;
using DomainLayer.Models;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;

namespace iCapPortal.Services
{
    public class UserManagementServices : IUserManagementRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();
        private Company oCompany;
        private Documents oDoc;
        private EmployeesInfo oEI;
        private long lRetCode;


        HttpContext context = HttpContext.Current;

        public UserManagementViewModel GetUserAccounts()
        {
            var model = new UserManagementViewModel();

            model.userAccounts = sql.GetData(query.GetUserAccounts(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new UserManagementViewModel.UserAccount
            {
                Id = x["EmpID"].ToString(),
                UserType = x["Position"].ToString(),
                Email = x["Email"].ToString(),
                UserName = $@"{x["FirstName"].ToString()} {x["LastName"].ToString()}",
                CreateDate = x["CreateDate"].ToString(),
                isActive = x["isActive"].ToString(),
            }).ToList();

            model.userTypes = sql.GetData(query.GetUserTypes(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new UserManagementViewModel.UserType
            {
                Code = x["Code"].ToString(),
                Name = x["Name"].ToString(),
            }).ToList();

            return model;
        }

        public UserManagementViewModel GetUserAccountDetails(int userID)
        {
            var model = new UserManagementViewModel();

            model.userAccountDetails = sql.GetData(query.GetUserAccountDetails(userID), sql.GetConnection("SAP")).AsEnumerable().Select(x => new UserManagementViewModel.UserAccount
            {
                Id = x["EmpID"].ToString(),
                FirstName = x["FirstName"].ToString(),
                MiddleName = x["MiddleName"].ToString(),
                LastName = x["LastName"].ToString(),
                Email = x["Email"].ToString(),
                Mobile = x["MobileNo"].ToString(),
                UserName = x["iCAPUser"].ToString(),
                Password = x["iCAPPass"].ToString(),
                isActive = x["isActive"].ToString(),
                iCAP = x["iCAP"].ToString(),
                Position = x["Position"].ToString(),
            }).FirstOrDefault();

            return model;
        }
        public string AddUserAccount(UserManagementViewModel.UserAccount model)
        {
            var result = string.Empty;
            try
            {
                if (sap.Login())
                {
                    //result = PostingHelpers.SBOResponse("Post", $@"EmployeesInfo", PostUser(model), "DocEntry");
                    result = PostUser(model);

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
        //public bool CreateUser(UserManagementViewModel.UserAccount model, string aspId)
        //{
        //    try
        //    {
        //        UserAccount userAccount = new UserAccount()
        //        {
        //            AspNetUserId = aspId,
        //            Username = model.UserName,
        //            Password = model.Password,
        //            FirstName = model.FirstName,
        //            MiddleName = model.MiddleName,
        //            LastName = model.LastName,
        //            ContactNumber = model.Mobile,
        //            Email = model.Email,
        //            CreateDate = DateTime.Now,
        //            IsActive = true,
        //            IcapUser = model.iCAP,
        //        };
        //        db.UserAccounts.Add(userAccount);
        //        db.SaveChanges();

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }

        //}
        public string UpdateUserAccount(UserManagementViewModel.UserAccount model)
        {
            var result = string.Empty;
            try
            {
                if (sap.Login())
                {
                    //result = PostingHelpers.SBOResponse("Patch", $@"EmployeesInfo({model.Id})", PatchUserAccount(model), "DocEntry");
                    result = UpdateUser(model);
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
        public string PostUser(UserManagementViewModel.UserAccount model)
        {
            string ret = "Post";
            string status = "";
            try
            {
                oEI = (EmployeesInfo)SAPAccess.oCompany.GetBusinessObject(BoObjectTypes.oEmployeesInfo);

                oEI.FirstName = model.FirstName;
                oEI.MiddleName = model.MiddleName;
                oEI.LastName = model.LastName;
                oEI.eMail = model.Email;
                oEI.MobilePhone = model.Mobile;
                oEI.Position = Convert.ToInt32(model.Position);

                oEI.Active = model.isActive == "true" ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;

                oEI.UserFields.Fields.Item("U_iCAPTUREUser").Value = model.iCAP == "true" ? "Y" : "N";
                oEI.UserFields.Fields.Item("U_iCAPUser").Value = model.UserName;
                oEI.UserFields.Fields.Item("U_iCAPPassword").Value = model.Password;
                //oEI.UserFields.Fields.Item("U_Comments").Value = $"Posted : ICapture {DateTime.Now} | Powered By: DIREC";

                lRetCode = oEI.Add();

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
        public string UpdateUser(UserManagementViewModel.UserAccount model)
        {
            string ret = "";
            string status = "";
            try
            {
                oEI = (EmployeesInfo)SAPAccess.oCompany.GetBusinessObject(BoObjectTypes.oEmployeesInfo);
             
               
                if(oEI.GetByKey(Convert.ToInt32(model.Id)) == true)
                {
                    oEI.FirstName = model.FirstName;
                    oEI.MiddleName = model.MiddleName;
                    oEI.LastName = model.LastName;
                    oEI.eMail = model.Email;
                    oEI.MobilePhone = model.Mobile;
                    oEI.Position = Convert.ToInt32(model.Position);

                    oEI.Active = model.isActive == "true" ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;

                    oEI.UserFields.Fields.Item("U_iCAPTUREUser").Value = model.iCAP == "true" ? "Y" : "N";
                    oEI.UserFields.Fields.Item("U_iCAPUser").Value = model.UserName;
                    oEI.UserFields.Fields.Item("U_iCAPPassword").Value = model.Password;
                    //oEI.UserFields.Fields.Item("U_Comments").Value = $"Posted : ICapture {DateTime.Now} | Powered By: DIREC";

                    lRetCode = oEI.Update();
                }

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
    }
}