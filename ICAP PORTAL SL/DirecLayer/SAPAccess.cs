using DomainLayer.ViewModels;
using SAPbobsCOM;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DirecLayer
{
    public class SAPAccess
    {
        public static Company oCompany;
        private BoDataServerTypes oSapServerType;
        private Documents oDoc;
        private long lRetCode;
        private int lErrCode;
        private string sErrMsg;
        public static MsSqlAccess sql = new MsSqlAccess();
        public static QueryHelper query = new QueryHelper();

        //private SAOContext dbSAO = new SAOContext();
        //private SAPContext dbSAP = new SAPContext();

        private static string con(string contype)
        { return ConfigurationManager.ConnectionStrings[contype].ConnectionString; }

        private static string GetconDetails(string contype, string value)
        {
            SqlConnectionStringBuilder bldr = new SqlConnectionStringBuilder(con(contype));
            return bldr[value].ToString();
        }

        //public SAPAccess()
        //{ LoadConfiguration(); }

        //private void LoadConfiguration()
        //{
        //    oConfig.DBConnection = con("SAP");

        //    oConfig.ServerType = ConfigurationManager.AppSettings["ServerType"].ToString();
        //    oConfig.LicenseServer = ConfigurationManager.AppSettings["LicenseServer"].ToString();
        //    oConfig.LicenseServerPort = ConfigurationManager.AppSettings["LicenseServerPort"].ToString();

        //    oConfig.Server = GetconDetails("SAP", "Data Source");
        //    oConfig.Database = GetconDetails("SAP", "Initial Catalog");
        //    oConfig.DBUserid = GetconDetails("SAP", "User ID");
        //    oConfig.DBPassword = GetconDetails("SAP", "Password");

        //    oConfig.UserID = ConfigurationManager.AppSettings["SAPUserID"].ToString();
        //    oConfig.Password = ConfigurationManager.AppSettings["SAPPassword"].ToString();
        //}

        public bool Login()
        {
            string ret = "Connected";
            try
            {
                var settings = sql.GetData(query.GetSLSettings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new
                {
                    URL = x["URL"].ToString(),
                    Port = x["Port"].ToString(),
                    ServerName = x["ServerName"].ToString(),
                    ServerType = x["ServerType"].ToString(),
                    ServerIPAddress = x["ServerIPAddress"].ToString(),
                    SAPDatabase = x["SAPDatabase"].ToString(),
                    SAPDBUserID = x["SAPDBUserID"].ToString(),
                    SAPDBPassword = x["SAPDBPassword"].ToString(),
                    SAPUserId = x["SAPUserId"].ToString(),
                    SAPPassword = x["SAPPassword"].ToString(),
                    SAPLicense = x["SAPLicense"].ToString(),
                }).FirstOrDefault();

                //string oLicense = settings.SLServerName;
                string oLicense = settings != null ? settings.SAPLicense : AppConfig.AppSettings("SAPLicense");

                //oLicense += settings != null ? (settings.Port != "" ? $":{settings.Port}" : "") : $":{AppConfig.AppSettings("Port")}";
                // if (settings.SLPort != "") { oLicense += $":{settings.SLPort}"; }

                int i = -1;
                Array value = Enum.GetValues(typeof(BoDataServerTypes));
                var type = settings != null ? $"{settings.ServerType}" : $"{AppConfig.AppSettings("ServerType")}";
                foreach (var item in Enum.GetValues(typeof(BoDataServerTypes)))
                {
                    i++;
                    if (type == item.ToString())
                    {
                        oSapServerType = (BoDataServerTypes)value.GetValue(i);
                        break;
                    }
                }

                oCompany = new Company()
                {
                    LicenseServer = oLicense,
                    //LicenseServer = "192.168.2.93",
                    DbServerType = oSapServerType,
                    Server = settings != null ? $"{settings.ServerName}" : $"{AppConfig.AppSettings("ServerName")}",
                    language = BoSuppLangs.ln_English,
                    UseTrusted = false,
                    DbUserName = settings.SAPUserId,
                    DbPassword = settings.SAPPassword,
                    CompanyDB = settings.SAPDatabase,
                    UserName = settings.SAPDBUserID,
                    Password = settings.SAPDBPassword,

                    //DbUserName = settings != null ? $"{settings.SAPUserId}" : $"{AppConfig.AppSettings("SAPUserId")}",
                    //DbPassword = settings != null ? $"{settings.SAPPassword}" : $"{AppConfig.AppSettings("SAPPassword")}",
                    //CompanyDB = settings != null ? $"{settings.SAPDatabase}" : $"{AppConfig.AppSettings("SAPDatabase")}",
                    //UserName = settings != null ? $"{settings.SAPDBUserID}" : $"{AppConfig.AppSettings("SAPDBUserID")}",
                    //Password = settings != null ? $"{settings.SAPDBPassword}" : $"{AppConfig.AppSettings("SAPDBPassword")}",
                };

                lRetCode = oCompany.Connect();

                if (lRetCode != 0)
                {
                    oCompany.GetLastError(out lErrCode, out sErrMsg);
                    ret = $"{lErrCode}-{sErrMsg}";
                    // CustomClass.Err("Login", ret);
                }
                else
                {
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }

        public string LoginByUser(string UserID, string Password, out string Name)
        {
            string ret = "Connected";
            Name = "";
            try
            {
                var userCheck = sql.GetData(query.FindUser(UserID), sql.GetConnection("SAP")).AsEnumerable().Select(x => new UserAccountViewModel.UserAccount
                {
                    Name = x["CompleteName"].ToString(),
                    FirstName = x["Fname"].ToString(),
                    MiddleName = x["Mname"].ToString(),
                    LastName = x["Lname"].ToString(),
                    Email = x["Email"].ToString(),
                    Username = x["iCAPUser"].ToString(),
                    Password = x["iCAPPassword"].ToString(),
                    iCAPuser = x["iCAPactive"].ToString(),
                    isActive = x["isActive"].ToString(),
                    UserType = x["iCAPUserType"].ToString(),
                }).FirstOrDefault();

                if (userCheck != null)
                {
                    Name = userCheck.Name;
                    if (userCheck.isActive == "N")
                    {
                        return "User is currently inactive";
                    }
                    else if (userCheck.Password != Password)
                    {
                        return "Password incorrect";
                    }
                    else if (userCheck.iCAPuser == "N")
                    {
                        return "Not a valid iCAP user";
                    }

                    System.Web.HttpContext.Current.Session["iCAPUserType"] = userCheck.UserType;

                    var settings = sql.GetData(query.GetSLSettings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new
                    {
                        URL = x["URL"].ToString(),
                        Port = x["Port"].ToString(),
                        ServerName = x["ServerName"].ToString(),
                        ServerType = x["ServerType"].ToString(),
                        ServerIPAddress = x["ServerIPAddress"].ToString(),
                        SAPDatabase = x["SAPDatabase"].ToString(),
                        SAPDBUserID = x["SAPDBUserID"].ToString(),
                        SAPDBPassword = x["SAPDBPassword"].ToString(),
                        SAPUserId = x["SAPUserId"].ToString(),
                        SAPPassword = x["SAPPassword"].ToString(),
                        SAPLicense = x["SAPLicense"].ToString(),
                    }).FirstOrDefault();

                    //string oLicense = settings.SLServerName;
                    //string oLicense = settings != null ? settings.ServerName : AppConfig.AppSettings("ServerName");
                    string oLicense = settings != null ? settings.SAPLicense : AppConfig.AppSettings("SAPLicense");
                    
                    ////TEMPORARY REMOVE PORT NUMBER: B1Localmachine will be the basis of setup
                    //oLicense += settings != null ? (settings.Port != "" ? $":{settings.Port}" : "") : $":{AppConfig.AppSettings("Port")}";

                    // if (settings.SLPort != "") { oLicense += $":{settings.SLPort}"; }

                    int i = -1;
                    Array value = Enum.GetValues(typeof(BoDataServerTypes));
                    var type = settings != null ? $"{settings.ServerType}" : $"{AppConfig.AppSettings("ServerType")}";
                    foreach (var item in Enum.GetValues(typeof(BoDataServerTypes)))
                    {
                        i++;
                        if (type == item.ToString())
                        {
                            oSapServerType = (BoDataServerTypes)value.GetValue(i);
                            break;
                        }
                    }

                    oCompany = new Company()
                    {
                        LicenseServer = oLicense,
                        //LicenseServer = "192.168.2.93:30000",
                        DbServerType = oSapServerType,
                        Server = settings != null ? $"{settings.ServerName}" : $"{AppConfig.AppSettings("ServerName")}",
                        language = BoSuppLangs.ln_English,
                        UseTrusted = false,
                        DbUserName = settings.SAPUserId,
                        DbPassword = settings.SAPPassword,
                        CompanyDB = settings.SAPDatabase,
                        UserName = settings.SAPDBUserID,
                        Password = settings.SAPDBPassword,
                        //DbUserName = settings != null ? $"{settings.SAPUserId}" : $"{AppConfig.AppSettings("SAPUserId")}",
                        //DbPassword = settings != null ? $"{settings.SAPPassword}" : $"{AppConfig.AppSettings("SAPPassword")}",
                        //CompanyDB = settings != null ? $"{settings.SAPDatabase}" : $"{AppConfig.AppSettings("SAPDatabase")}",
                        //UserName = settings != null ? $"{settings.SAPDBUserID}" : $"{AppConfig.AppSettings("SAPDBUserID")}",
                        //Password = settings != null ? $"{settings.SAPDBPassword}" : $"{AppConfig.AppSettings("SAPDBPassword")}",
                    };

                    lRetCode = oCompany.Connect();
                    if (lRetCode != 0)
                    {
                        oCompany.GetLastError(out lErrCode, out sErrMsg);
                        ret = $"{lErrCode}-{sErrMsg}";
                    }
                    else
                    {
                        return "success";
                    }
                }
                else
                {
                    return "User not exists";
                }
            }
            catch (Exception ex) { ret = ex.Message; }
            return ret;
        }

        //private void Logout()
        //{
        //    if (oCompany.Connected == true)
        //    { oCompany.Disconnect(); }
        //}

        //public bool CheckSession()
        //{
        //    bool ret = true;
        //    try
        //    {
        //        if (oCompany == null)
        //        { ret = false; }
        //        else
        //        { ret = oCompany.Connected; }

        //        if (ret == true)
        //        {
        //            oCompany.Disconnect();
        //            ret = false;
        //        }
        //    }
        //    catch { ret = false; }
        //    return ret;
        //}
    }
}
