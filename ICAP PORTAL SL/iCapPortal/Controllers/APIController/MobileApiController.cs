using DirecLayer;
using DomainLayer.Models;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories.ApiRepository;
using Newtonsoft.Json.Linq;
using SAPbobsCOM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
namespace iCapPortal.Controllers.APIController
{
    [RoutePrefix("Dbti/Api")]
    public class MobileApiController : ApiController
    {
        private int lErrCode;
        private string sErrMsg;
        public static MsSqlAccess sql = new MsSqlAccess();
        public static QueryHelper query = new QueryHelper();
        private EmployeesInfo oEI;
        private Documents oDoc;
        private long lRetCode;


        ApplicationDbContext db = new ApplicationDbContext();
        private readonly IMobileApiRepository _repo;

        //[HttpPost]
        //[Route("Login")]
        //public string Login(LoginViewModel json)
        //{
        //    //string Username = json["Username"].ToString();
        //    //string Password = json["Password"].ToString();
        //    string Username = json.Username;
        //    string Password = json.Password;

        //    string result = LoginByUser(Username, Password);
        //    return result;
        //}

        //public string LoginByUser(string UserID, string Password)
        //{
        //    string ret = "Connected";
        //    try
        //    {
        //        var userCheck = sql.GetData(query.FindUser(UserID), sql.GetConnection("SAP")).AsEnumerable().Select(x => new UserAccountViewModel.UserAccount
        //        {
        //            FirstName = x["Fname"].ToString(),
        //            MiddleName = x["Mname"].ToString(),
        //            LastName = x["Lname"].ToString(),
        //            Email = x["Email"].ToString(),
        //            Username = x["iCAPUser"].ToString(),
        //            Password = x["iCAPPassword"].ToString(),
        //            iCAPuser = x["iCAPactive"].ToString(),
        //            isActive = x["isActive"].ToString(),
        //        }).FirstOrDefault();

        //        if (userCheck != null)
        //        {
        //            if (userCheck.isActive == "N")
        //            {
        //                return "User is currently inactive";
        //            }
        //            else if (userCheck.Password != Password)
        //            {
        //                return "Password incorrect";
        //            }
        //            else if (userCheck.iCAPuser == "N")
        //            {
        //                return "Invalid login attempt";
        //            }
        //            else
        //            {
        //                return "success";
        //            }
        //        }
        //        else
        //        {
        //            return "User not exists";
        //        }
        //    }
        //    catch (Exception ex) { ret = ex.Message; }
        //    return ret;
        //}

        [HttpGet]
        [Route("SyncUser")]
        public List<MobileViewModel.UserViewModel> SyncUser()
        {
            string query = $"SELECT empID, " +
                $"(firstName + ' ' + lastName) [CompleteName], " +
                $"firstName as Fname, " +
                $"middleName as Mname, " +
                $"lastName as Lname, " +
                $"Email as Email, " +
                $"U_iCAPUser as iCAPUser, " +
                $"U_iCAPPassword as iCAPPassword, " +
                $"U_iCAPTUREUser as iCAPactive, " + 
                $"Active as isActive FROM OHEM " +
                $"Where U_iCAPTUREUser = 'Y' ";

            var users = sql.GetData(query, sql.GetConnection("SAP"))?.AsEnumerable()?.Select(x => new MobileViewModel.UserViewModel
            {
                Id = Convert.ToInt32(x["empID"].ToString()),
                FirstName = x["Fname"].ToString(),
                MiddleName = x["Mname"].ToString(),
                LastName = x["Lname"].ToString(),
                Email = x["Email"].ToString(),
                Username = x["iCAPUser"].ToString(),
                Password = x["iCAPPassword"].ToString(),
                iCAPuser = x["iCAPactive"].ToString(),
                isActive = x["isActive"].ToString(),
            }).ToList() ?? new List<MobileViewModel.UserViewModel>();

            return users;
        }

        [HttpGet]
        [Route("SyncBp")]
        public List<MobileViewModel.BPViewModel> SyncBp()
        {

            string query = "select T0.CardCode as CardCode, T0.CardFName as CardName from OCRD T0 where CardName <> 'NULL' and CardType = 'S' and T0.QryGroup3 = 'Y'";
            var bps = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.BPViewModel
            {
                CardCode = x["CardCode"].ToString(),
                CardName = x["CardName"].ToString()
            }).ToList();

            return bps;
        }


        [HttpGet]
        [Route("SyncStore")]
        public List<MobileViewModel.StoreViewModel> SyncStore()
        {
            string query = "select T0.CardCode as CardCode, T0.CardFName as CardName from OCRD T0 where CardName <> 'NULL' and CardType = 'C' and T0.QryGroup2 = 'Y' and T0.frozenFor <> 'Y'";
            var store = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.StoreViewModel
            {
                StoreCode = x["CardCode"].ToString(),
                StoreName = x["CardName"].ToString()
            }).ToList();

            return store;
        }

        [HttpPost]
        [Route("UploadUser")]
        public string UploadUser(JObject json)
        {
            SAPAccess sap = new SAPAccess();
            MobileViewModel.UserViewModel model = new MobileViewModel.UserViewModel
            {
                Email = json["Email"].ToString(),
                FirstName = json["FirstName"].ToString(),
                LastName = json["LastName"].ToString(),
                MiddleName = json["MiddleName"].ToString(),
                Password = json["Password"].ToString(),
                Username = json["Username"].ToString(),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
            };
            var result = string.Empty;
            bool isSuccess = false;
            try
            {
                if (sap.Login())
                {
                    //result = PostingHelpers.SBOResponse("Patch", $@"EmployeesInfo({model.Id})", PatchUserAccount(model), "DocEntry");
                    result = UpdateUser(model);
                    if (!result.Contains("error"))
                    {
                        isSuccess = true;
                        return result;
                    }
                }
                return $"Error : {result}";
            }

            catch (Exception ex)
            {
                result = ex.Message;
                return $"Error {ex}";
            }
            finally
            {

                CreateUserTransactionLog(result, model.EmpId, isSuccess);
            }

        }

        public string UpdateUser(MobileViewModel.UserViewModel model)
        {
            string ret = "";
            string status = "";
            try
            {
                oEI = (EmployeesInfo)SAPAccess.oCompany.GetBusinessObject(BoObjectTypes.oEmployeesInfo);

                if (oEI.GetByKey(Convert.ToInt32(model.EmpId)) == true)
                {
                    oEI.FirstName = model.FirstName;
                    oEI.MiddleName = model.MiddleName;
                    oEI.LastName = model.LastName;
                    oEI.eMail = model.Email;

                    oEI.Active = model.isActive == "true" ? BoYesNoEnum.tYES : BoYesNoEnum.tNO;

                    oEI.UserFields.Fields.Item("U_iCAPUser").Value = model.Username;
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


        [HttpPost]
        [Route("UploadManual")]
        public string UploadManual(JObject json)
        {
            //TRA-00002
            //string q = $@"SELECT DISTINCT ItemCode FROM OSRN WHERE MnfSerial = '{json["CardCode"].ToString()}'";
            //var itemCode = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel
            {
                AssignedTechnician = json["AssignedTechnician"].ToString(),
                CardCode = json["CardCode"].ToString(),
                CardName = json["CardName"].ToString(),
                Method = json["Method"].ToString(),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
                ScannedDate = json["ReadDate"].ToString(),
                Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
                {
                    new MobileViewModel.MarketingDocumentRowViewModel
                    {
                        ImageArray = Convert.FromBase64String(json["Image"].ToString()),
                        SignatureImageArray = Convert.FromBase64String(json["Signature"].ToString()),
                        ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        Meter = json["MeterReading"].ToString(),
                        Price = 0,
                    }
                }
            };
            string meterReading = "";
            var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            foreach (var row in viewModel.Rows)
            {
                meterReading = row.Meter;
                double meterDouble = Convert.ToDouble(row.Meter);
                var serialConversion = GetSerialConversion(viewModel.CardCode, meterDouble);
                row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
                row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
                row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
                row.Warehouse = serialConversion.Warehouse;
                row.Meter = meterReading;
                //\\192.168.2.12\technical\CONSULTANTS\nitullano_d

                row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

                string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

                CreateDirectory(gasMeterDirectory);
                CreateDirectory(acknowledgementDirectory);

                string filename = $"M-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                string acknowledgeFilename = $"A-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                var filePath = Path.Combine(gasMeterDirectory, filename);
                var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                row.ImagePath = filePath;
                row.AcknowledgeImagePath = acknowledgeFilePath;

                row.FileName = filename;
                row.AcknowledgeFileName = acknowledgeFilename;

                row.Image.Save(filePath, ImageFormat.Jpeg);
                ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                #region SIGNATURE_WHITE_BACKGROUND
                Bitmap bmp = new Bitmap(row.SignatureImage.Width, row.SignatureImage.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawImage(row.SignatureImage, new Rectangle(new Point(), row.SignatureImage.Size), new Rectangle(new Point(), row.SignatureImage.Size), GraphicsUnit.Pixel);
                }
                bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                #endregion

                //string ftpUrl = AppConfig.AppSettings("FtpUrl");
                //if (ftpUrl != "")
                //{
                //    using (var client = new WebClient())
                //    {
                //        //client.Credentials = new NetworkCredential("FTPAdmin", "Ftp1234");
                //        client.UploadFile($"{ftpUrl}{filename}", WebRequestMethods.Ftp.UploadFile, filePath);
                //        client.UploadFile($"{ftpUrl}{acknowledgeFilename}", WebRequestMethods.Ftp.UploadFile, filePath);
                //    }
                //}
            }
            string resultString = "";
            SAPAccess sap = new SAPAccess();
            if (sap.Login())
            {
                var result = CreateDocument2(viewModel, BoObjectTypes.oOrders, meterReading);
                string docEntry = "";
                bool isSuccess = false;
                resultString = result;

                if (result.Contains("Successfully"))
                {
                    SAPAccess.oCompany.GetNewObjectCode(out docEntry);
                    isSuccess = true;
                    CreateTransactionLogs(viewModel, result, isSuccess, docEntry);
                }
            }
            return resultString;
        }

        //New created by erwin
        public string CreateDocument2(MobileViewModel.MarketingDocumentViewModel viewModel, BoObjectTypes document, string meter)
        {
            string previousAmount = "";
            string q = $@"SELECT
                            T1.CardCode
                            FROM OSRN T0 INNER JOIN OCRD T1
                            ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                            WHERE T0.MnfSerial = '{viewModel.CardCode}'";
            var CardCode = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            string a = $@"SELECT
                            T0.U_TechnicianName
                            FROM OSRN T0 INNER JOIN OCRD T1
                            ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                            WHERE T0.MnfSerial = '{viewModel.CardCode}'";
            var Technician = sql.GetData(a, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            string custGroup = $@"SELECT T0.[U_CustGrp] FROM OSRN T0 WHERE T0.[MnfSerial] = '{viewModel.CardCode}'";
            var CustomerGroup = sql.GetData(custGroup, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            string previous = $@"select top 1 ISNULL(b.U_Present, 0) as U_Present from ORDR as a inner join RDR1 as b on a.DocEntry = b.DocEntry
                where a.U_GasMeterSerial = '{viewModel.CardCode}' order by DocDueDate desc";
            var previousMeter = sql.GetData(previous, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
           
            if (previousMeter == null){previousAmount = "0.00";} else{previousAmount = previousMeter["U_Present"].ToString();}

            string tenant = $@"SELECT
                           T0.U_TenantName
                            FROM OSRN T0 INNER JOIN OCRD T1
                            ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                            WHERE T0.MnfSerial = '{viewModel.CardCode}'";
            var tenantName = sql.GetData(tenant, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            oDoc = SAPAccess.oCompany.GetBusinessObject(document);
            oDoc.CardCode = CardCode;
            oDoc.DocDueDate = Convert.ToDateTime(viewModel.ScannedDate);
            oDoc.PaymentGroupCode = GetPaymentGroup(CardCode);
            oDoc.DocTotal = 0;
            oDoc.Lines.LineTotal = 0;
            oDoc.Address = "";
            oDoc.UserFields.Fields.Item("Comments").Value = viewModel.Remarks;
            oDoc.UserFields.Fields.Item("U_ICAP").Value = $"Y";
            oDoc.UserFields.Fields.Item("U_TenantName").Value = tenantName.ToString();
            oDoc.UserFields.Fields.Item("U_GasMeterSerial").Value = viewModel.CardCode;
            oDoc.UserFields.Fields.Item("U_Remarks").Value = $"Posted via ICAPTURE Mobile last {DateTime.Now}";
            oDoc.UserFields.Fields.Item("U_ScannedDate").Value = viewModel.ScannedDate.ToString();
            oDoc.UserFields.Fields.Item("U_Method").Value = viewModel.Method;
            oDoc.UserFields.Fields.Item("U_AssignedTechnician").Value = Technician;
            oDoc.UserFields.Fields.Item("U_CustGroup").Value = CustomerGroup.ToString();
            var oLines = oDoc.Lines;
            foreach (var item in viewModel.Rows)
            {
                string type = $@"select  T0.ItemCode, T0.ItemName, T1.AltQty,UO.UomCode,T1.BaseQty,
                             (select UomEntry from OUOM where UomCode = OS.U_InvUOM) as BaseUOMEntry, 
                             (select UomCode from OUOM where UomCode = OS.U_InvUOM) as BaseUOMCode, 
                             OS.DistNumber, OS.U_InvUOM, OS.Location as UOMEntry,
                             ({item.Meter} / T1.BaseQty) as Quantity
                             from OITM T0
                             inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
                             inner join OUOM UO on T1.UomEntry = UO.UomEntry
                             inner join OSRN OS on UO.UomEntry = OS.Location
                             where T0.ItemCode = '{item.ItemCode}' and OS.DistNumber = '{viewModel.CardCode}'";
                var BaseUom = sql.GetData(type, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

                string warehouse = $@"select * from OWHS where WhsCode = '{item.Warehouse}'";
                var whs = sql.GetData(warehouse, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

                decimal cosump = Math.Abs(Convert.ToDecimal(item.Meter) - Convert.ToDecimal(previousAmount));
                decimal qtyInv = Math.Abs(Convert.ToDecimal(cosump) * Convert.ToDecimal(BaseUom["BaseQty"].ToString()));
                oLines.ItemCode = item.ItemCode;
                oLines.Price = item.Price;
                oLines.Quantity = Convert.ToDouble(cosump.ToString());
                oLines.UserFields.Fields.Item("U_Meter").Value = item.Meter;
                oLines.UserFields.Fields.Item("U_AttachmentMeter").Value = item.FileName;
                oLines.UserFields.Fields.Item("U_AttachmentAcknowledgement").Value = item.AcknowledgeFileName;
                oLines.WarehouseCode = item.Warehouse;
                oLines.UserFields.Fields.Item("U_WhsName").Value = whs["WhsName"].ToString();
                oLines.UserFields.Fields.Item("OcrCode").Value = ""; //BusinessUnit
                oLines.UserFields.Fields.Item("Project").Value = ""; //project
                oLines.UserFields.Fields.Item("OcrCode2").Value = ""; //department
                oLines.UoMEntry = item.UomEntry;
                oLines.UserFields.Fields.Item("U_Present").Value = item.Meter;
                oLines.UserFields.Fields.Item("U_Previous").Value = previousAmount.ToString();
                oLines.UserFields.Fields.Item("U_Consumption").Value = cosump.ToString();
                oLines.InventoryQuantity = Convert.ToDouble(qtyInv.ToString());
                if (item.Uom.Contains("HP"))
                {
                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"High";
                }
                else if (item.Uom.Contains("LP"))
                {
                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"Low";
                }
                else if (item.Uom.Contains("SP"))
                {
                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"SP";
                }
                else
                {
                    oLines.UserFields.Fields.Item("U_PressureType").Value = $"NONE";
                }
                oLines.Add();
            }

            lRetCode = oDoc.Add();
            if (lRetCode != 0)
            {
                SAPAccess.oCompany.GetLastError(out lErrCode, out sErrMsg);
                return "Failed Posted " + sErrMsg;
                //return SAPAccess.oCompany.GetLastErrorDescription();
            }
            else
            {
                return "Posted Successfully.";
            }
        }


        public string CreateDocument(MobileViewModel.MarketingDocumentViewModel viewModel, BoObjectTypes document)
        {
            string q = $@"SELECT
                            T1.CardCode
                            FROM OSRN T0 INNER JOIN OCRD T1
                            ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                            WHERE T0.MnfSerial = '{viewModel.CardCode}'";
            var CardCode = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            string a = $@"SELECT
                            T0.U_TechnicianName
                            FROM OSRN T0 INNER JOIN OCRD T1
                            ON convert(nvarchar(500),T0.Notes) = T1.ChannlBP
                            WHERE T0.MnfSerial = '{viewModel.CardCode}'";
            var Technician = sql.GetData(a, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();

            oDoc = SAPAccess.oCompany.GetBusinessObject(document);
            oDoc.CardCode = CardCode;
            oDoc.DocDueDate = Convert.ToDateTime(viewModel.ScannedDate);
            oDoc.PaymentGroupCode = GetPaymentGroup(CardCode);
            oDoc.DocTotal = 0;
            oDoc.Lines.LineTotal = 0;
            oDoc.Address = "";
            oDoc.UserFields.Fields.Item("U_Remarks").Value = $"Posted via ICAPTURE Mobile last {DateTime.Now}";
            oDoc.UserFields.Fields.Item("U_ScannedDate").Value = viewModel.ScannedDate;
            oDoc.UserFields.Fields.Item("U_Method").Value = viewModel.Method;
            oDoc.UserFields.Fields.Item("U_AssignedTechnician").Value = viewModel.AssignedTechnician;
            oDoc.UserFields.Fields.Item("U_ICAP").Value = $"Y";
            oDoc.UserFields.Fields.Item("U_TenantName").Value = Technician;

            var oLines = oDoc.Lines;
            foreach (var item in viewModel.Rows)
            {
                oLines.ItemCode = item.ItemCode;
                oLines.Price = item.Price;
                oLines.Quantity = item.Quantity;
                oLines.UserFields.Fields.Item("U_Meter").Value = item.Meter;
                oLines.UserFields.Fields.Item("U_AttachmentMeter").Value = item.FileName;
                oLines.UserFields.Fields.Item("U_AttachmentAcknowledgement").Value = item.AcknowledgeFileName;
                //oLines.UserFields.Fields.Item("UomCode").Value = item.Uom;
                oLines.WarehouseCode = item.Warehouse;
                oLines.UoMEntry = item.UomEntry;
                oLines.CostingCode2 = "SALES";
                oLines.Add();
            }

            lRetCode = oDoc.Add();
            if (lRetCode != 0)
            {
                return SAPAccess.oCompany.GetLastErrorDescription();
            }
            else
            {
                return "Posted Successfully";
            }
        }

        public int GetPaymentGroup(string CardCode)
        {
            string query = $@"select T0.CardName, T0.GroupNum, T1.PymntGroup  from OCRD T0 join OCTG T1 on T0.GroupNum = T1.GroupNum where T0.CardCode = '{CardCode}'";

            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();

            int groupCode = 0;
            if (row != null)
            {
                groupCode = Convert.ToInt32(row["GroupNum"].ToString());
            }
            return groupCode;
        }

        public void CreateDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                Console.WriteLine("That path exists already.");
                return;
            }

            DirectoryInfo di = Directory.CreateDirectory(path);

        }


        public string CreateTransactionLogs(MobileViewModel.MarketingDocumentViewModel viewModel, string Message, bool IsSuccess, string DocEntry)
        {
            TransactionLogModel model = new TransactionLogModel
            {
                AssignedTechnician = viewModel.AssignedTechnician,
                CardCode = viewModel.CardCode,
                CardName = viewModel.CardName,
                DocEntry = DocEntry,
                ImagePath = viewModel.Rows.FirstOrDefault()?.FileName ?? "",
                IssSuccess = IsSuccess,
                ItemCode = viewModel.Rows.First().ItemCode,
                Message = Message,
                Meter = viewModel.Rows.First().Meter,
                Method = viewModel.Method,
                ReadDate = viewModel.ScannedDate,
                EmpId = viewModel.EmpId,
                AcknowledgementImagePath = viewModel.Rows.FirstOrDefault()?.AcknowledgeFileName ?? "",
                ReadingType = viewModel.ReadingType,
                Remarks = viewModel.Remarks,
                //// new added field -epi
                Status = viewModel.Status,
                Technician = viewModel.Technician,
                TenantRep = viewModel.TenantRep,
                ScanDate = viewModel.ScanDate,
                CreateDate = DateTime.Now
            };

            db.TransactionLogs.Add(model);
            db.SaveChanges();
            return "Successfully Posted!";
        }

        [HttpPost]
        [Route("SyncTransactionLogs")]
        public MobileViewModel.SyncTransactionLogsViewModel SyncTransationLogs(JObject json)
        {
            var empId = Convert.ToInt32(json["EmpId"].ToString());

            var gasMeters = db.TransactionLogs
                                    .Where(x => x.EmpId == empId && x.IssSuccess)
                                    .ToList()
                                    .Select(x => new MobileViewModel.TransactionLogViewModel
                                    {
                                        CardCode = x.CardCode,
                                        CardName = x.CardName,
                                        DocEntry = x.DocEntry,
                                        EmpId = x.EmpId,
                                        Id = x.Id,
                                        IssSuccess = x.IssSuccess,
                                        Message = x.Message,
                                        Meter = x.Meter,
                                        Method = x.Method,
                                        ReadDate = x.ReadDate
                                    }).OrderByDescending(x => x.ReadDate)
                                    .ToList();

            //string query3 = $@"select * from GasTankModels  where EmpId = '{empId}'";
            //var gasTank = sql.GetData(query3, sql.GetConnection("ICapWeb"))?.AsEnumerable()?.ToList()?.Select(x => x["Serial"].ToString())?.ToList() ?? new List<string>();
            //string serial = "";
            //string store = "";
            //var gastanks = new List<MobileViewModel.GasTankViewModel>();
            //foreach (var row in gasTank)
            //{
            //    serial = row;

            //    string query4 = $@"select WhsCode as Code, WhsName as Name from OWHS where WhsCode = '{serial}'
            //                        union
            //                        select CardCode as Code,CardName as Name from OCRD where CardCode = '{serial}'";
            //    var stores = sql.GetData(query3, sql.GetConnection("SAP"))?.AsEnumerable()?.ToList()?.Select(x => x["Name"].ToString())?.ToList() ?? new List<string>();

            //    foreach (var row2 in gasTank)
            //    {
            //        store = row2;

            var gastanks = db.GasTanks
                    .Where(x => x.EmpId == empId)
                    .ToList()
                    .Select(x => new MobileViewModel.GasTankViewModel
                    {
                        AssignedTechnician = x.AssignedTechnician,
                        EmpId = x.EmpId,
                        Id = x.Id,
                        ReadDate = x.ReadDate,
                        Reading = x.Reading,
                        Serial = x.Serial,
                        ToSync = x.ToSync,
                        Store = GetStore(x.Serial),
                    }).OrderByDescending(x => x.ReadDate)
                    .ToList();
            //    };

            //};


            var truckmeters = db.TruckMeters
                                .Where(x => x.EmpId == empId)
                                .ToList()
                                .Select(x => new MobileViewModel.TruckMeterViewModel
                                {
                                    AssignedTechnician = x.AssignedTechnician,
                                    DrNumber = x.DrNumber,
                                    EmpId = x.EmpId,
                                    Id = x.Id,
                                    Image = x.Image,
                                    ReadDate = x.ReadDate,
                                    Reading = x.Reading,
                                    Serial = x.Serial,
                                    Signature = x.Signature,
                                    Supplier = x.Supplier,
                                    ToSync = x.ToSync
                                }).OrderByDescending(x => x.ReadDate)
                                .ToList();

            MobileViewModel.SyncTransactionLogsViewModel transactionLogs = new MobileViewModel.SyncTransactionLogsViewModel
            {
                GasMeterLogs = gasMeters,
                GastankLogs = gastanks,
                TruckMeterLogs = truckmeters
            };
            return transactionLogs;
        }

        public string GetStore(string serial)
        {
            string store = "";
            string query4 = $@"	select WhsName as Name from  OWHS  where U_SerialNo = '{serial}'";
            var stores = sql.GetData(query4, sql.GetConnection("SAP"))?.AsEnumerable()?.ToList()?.Select(x => x["Name"].ToString())?.ToList() ?? new List<string>();

            foreach (var row2 in stores)
            {
                store = row2;
            }
            return store;
        }

        [HttpPost]
        [Route("UploadData")]
        public MobileViewModel.UploadDataViewModel UploadData(JObject json)
        {
            JObject userObject = JObject.Parse(json["User"].ToString());
            JArray uploads = JArray.Parse(json["Uploads"].ToString());
            JArray tanks = JArray.Parse(json["GasTanks"].ToString());

            MobileViewModel.UserViewModel userViewModel = new MobileViewModel.UserViewModel
            {
                Email = userObject["Email"].ToString(),
                FirstName = userObject["FirstName"].ToString(),
                LastName = userObject["LastName"].ToString(),
                MiddleName = userObject["MiddleName"].ToString(),
                Password = userObject["Password"].ToString(),
                Username = userObject["Username"].ToString(),
                EmpId = Convert.ToInt32(userObject["EmpId"].ToString()),
                Id = Convert.ToInt32(userObject["Id"].ToString()),
                ToSync = Convert.ToBoolean(userObject["ToSync"].ToString()),
            };
            List<MobileViewModel.UploadViewModel> uploadViewModels = new List<MobileViewModel.UploadViewModel>();
            foreach (JObject upload in uploads)
            {
                var viewModel = new MobileViewModel.UploadViewModel
                {
                    AssignedTechnician = upload["AssignedTechnician"].ToString(),
                    CardCode = upload["CardCode"].ToString(),
                    CardName = upload["CardName"].ToString(),
                    Method = upload["Method"].ToString(),
                    EmpId = Convert.ToInt32(upload["EmpId"].ToString()),
                    //ReadDate = Convert.ToDateTime(upload["ReadDate"].ToString()),
                    ReadDate = upload["ReadDate"].ToString(),
                    Image = Convert.FromBase64String(upload["Image"].ToString()),
                    Signature = Convert.FromBase64String(upload["Signature"].ToString()),
                    IsSync = false,
                    MeterReading = upload["MeterReading"].ToString(),
                    PreviousReading = upload["PreviousReading"].ToString(),
                    UploadId = Convert.ToInt32(upload["Id"].ToString()),
                };

                uploadViewModels.Add(viewModel);
            }

            MobileViewModel.ReturnMessageViewModel userReturnMessage = new MobileViewModel.ReturnMessageViewModel();
            if (userViewModel.ToSync)
            {

                try
                {
                    userReturnMessage.Id = userViewModel.EmpId;
                    var syncUser = new SyncUserModel
                    {
                        CreateDate = DateTime.Now,
                        Email = userViewModel.Email,
                        EmpId = userViewModel.EmpId,
                        FirstName = userViewModel.FirstName,
                        IsActive = true,
                        IsSync = false,
                        LastName = userViewModel.LastName,
                        MiddleName = userViewModel.MiddleName,
                        Password = userViewModel.Password,
                        Username = userViewModel.Username
                    };
                    db.SyncUsers.Add(syncUser);
                    db.SaveChanges();
                    userReturnMessage.Message = "Success";
                }
                catch (Exception ex)
                {
                    userReturnMessage.Message = $"SavingError : {ex.Message}";
                }
            }
            else
            {
                userReturnMessage.Message = "Not For Sync";
                userReturnMessage.Id = 0;
            }

            List<MobileViewModel.ReturnMessageViewModel> uploadReturnMessages = new List<MobileViewModel.ReturnMessageViewModel>();
            foreach (var upload in uploadViewModels)
            {
                MobileViewModel.ReturnMessageViewModel uploadReturnMessage = new MobileViewModel.ReturnMessageViewModel();

                Image img = (Bitmap)((new ImageConverter()).ConvertFrom(upload.Image));
                Image sig = (Bitmap)((new ImageConverter()).ConvertFrom(upload.Signature));
                string filename = $"SI-{upload.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                string acknowledgeFilename = $"SS-{upload.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
                var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
                string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");
                var filePath = Path.Combine(gasMeterDirectory, filename);
                var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                img.Save(filePath, ImageFormat.Jpeg);
                ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                #region SIGNATURE_WHITE_BACKGROUND
                Bitmap bmp = new Bitmap(sig.Width, sig.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawImage(sig, new Rectangle(new Point(), sig.Size), new Rectangle(new Point(), sig.Size), GraphicsUnit.Pixel);
                }
                bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                #endregion

                uploadReturnMessage.Id = upload.UploadId;
                try
                {
                    var syncUpload = new SyncUploadModel
                    {
                        AssignedTechnician = upload.AssignedTechnician,
                        CardCode = upload.CardCode,
                        CardName = upload.CardName,
                        CreateDate = DateTime.Now,
                        EmpId = upload.EmpId,
                        //Image = upload.Image,
                        IsActive = true,
                        IsSync = false,
                        MeterReading = upload.MeterReading,
                        PreviousReading = upload.PreviousReading,
                        Method = upload.Method,
                        ReadDate = upload.ReadDate,
                        //Signature = upload.Signature,
                        ImagePath = filename,
                        AcknowledgeImagePath = acknowledgeFilename,
                    };

                    db.SyncUploads.Add(syncUpload);
                    db.SaveChanges();
                    uploadReturnMessage.Message = "Successful";
                }
                catch (Exception ex)
                {
                    uploadReturnMessage.Message = $"SavingError : {ex.Message}";
                }
                uploadReturnMessages.Add(uploadReturnMessage);
            }

            List<MobileViewModel.ReturnMessageViewModel> tankReturnMessages = new List<MobileViewModel.ReturnMessageViewModel>();

            foreach (JObject tank in tanks)
            {
                MobileViewModel.ReturnMessageViewModel tankReturnMessage = new MobileViewModel.ReturnMessageViewModel();
                MobileViewModel.GasTankViewModel viewmodel = new MobileViewModel.GasTankViewModel
                {
                    AssignedTechnician = tank["AssignedTechnician"].ToString(),
                    Id = Convert.ToInt32(tank["Id"].ToString()),
                    ReadDate = Convert.ToDateTime(tank["ReadDate"].ToString()),
                    Reading = tank["Reading"].ToString(),
                    Serial = tank["Serial"].ToString(),
                    //ToSync = Convert.ToBoolean(tank["ToSync"].ToString()),
                    EmpId = Convert.ToInt32(tank["EmpId"].ToString()),
                    Image = Convert.FromBase64String(tank["Image"].ToString()),
                    Signature = Convert.FromBase64String(tank["Signature"].ToString()),
                };

                tankReturnMessage.Id = viewmodel.Id;


                try
                {
                    GasTankModel model = new GasTankModel
                    {
                        AssignedTechnician = viewmodel.AssignedTechnician,
                        CreateDate = DateTime.Now,
                        EmpId = viewmodel.EmpId,
                        ReadDate = viewmodel.ReadDate,
                        Reading = viewmodel.Reading,
                        Serial = viewmodel.Serial,
                        ToSync = false,
                        Image = viewmodel.Image,
                        Signature = viewmodel.Signature
                    };
                    db.GasTanks.Add(model);
                    db.SaveChanges();
                    tankReturnMessage.Message = $"Success";

                }
                catch (Exception ex)
                {
                    tankReturnMessage.Message = $"Error: {ex.Message}";
                }
                tankReturnMessages.Add(tankReturnMessage);
            }


            MobileViewModel.UploadDataViewModel UploadReturn = new MobileViewModel.UploadDataViewModel
            {
                UploadReturnMessages = uploadReturnMessages,
                UserReturnMessage = userReturnMessage,
                TankReturnMessages = tankReturnMessages,
            };
            return UploadReturn;

        }


        [HttpGet]
        [Route("BatchUpload")]
        public void UploadBatch()
        {
            var users = db.SyncUsers
                          .Where(x => !x.IsSync)
                          .ToList()
                          .Select(x => new MobileViewModel.UserViewModel
                          {
                              Email = x.Email,
                              EmpId = x.EmpId,
                              FirstName = x.FirstName,
                              Id = x.Id,
                              isActive = x.IsActive ? "Y" : "N",
                              LastName = x.LastName,
                              MiddleName = x.MiddleName,
                              Password = x.Password,
                              Username = x.Username
                          })
                          .ToList();

            var uploads = db.SyncUploads
                            .Where(x => !x.IsSync)
                            .ToList()
                            .Select(x => new MobileViewModel.MarketingDocumentViewModel
                            {
                                Id = x.Id,
                                AssignedTechnician = x.AssignedTechnician,
                                CardCode = x.CardCode,
                                CardName = x.CardName,
                                EmpId = x.EmpId,
                                Method = x.Method,
                                ScannedDate = x.ReadDate,
                                Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
                                {
                                    new MobileViewModel.MarketingDocumentRowViewModel
                                    {
                                        ItemCode =  AppConfig.AppSettings("GasMeterCode"),
                                        ImageArray = x.Image,
                                        SignatureImageArray = x.Signature,
                                        Meter = x.MeterReading,
                                        Price = 0,
                                        Quantity = 1,
                                    }
                                }
                            })
                            .ToList();
            var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";

            foreach (var upload in uploads)
            {

                foreach (var row in upload.Rows)
                {

                    double meterDouble = Convert.ToDouble(row.Meter);
                    var serialConversion = GetSerialConversion(upload.CardCode, meterDouble);
                    row.Quantity = serialConversion.Quantity;
                    row.Uom = serialConversion.InventoryUom;
                    row.UomEntry = serialConversion.UomEntry;
                    //\\192.168.2.12\technical\CONSULTANTS\nitullano_d
                    //string directory = HttpContext.Current.Server.MapPath("~/UploadedFiles/");
                    //row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                    //CreateDirectory(directory);
                    //string filename = $"{upload.CardCode} {DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                    //var filePath = Path.Combine(directory, filename);
                    //row.ImagePath = filePath;
                    //row.FileName = filename;
                    //row.Image.Save(filePath, ImageFormat.Jpeg);

                    //using (var client = new WebClient())
                    //{
                    //    string ftpUrl = AppConfig.AppSettings("FtpUrl");
                    //    //client.Credentials = new NetworkCredential("FTPAdmin", "Ftp1234");
                    //    client.UploadFile($"{ftpUrl}{filename}", WebRequestMethods.Ftp.UploadFile, filePath);
                    //}

                    row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                    row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

                    string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                    string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

                    CreateDirectory(gasMeterDirectory);
                    CreateDirectory(acknowledgementDirectory);


                    string filename = $"M {upload.CardCode} {DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                    string acknowledgeFilename = $"A {upload.CardCode} {DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                    var filePath = Path.Combine(gasMeterDirectory, filename);
                    var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                    row.ImagePath = filePath;
                    row.AcknowledgeImagePath = acknowledgeFilePath;

                    row.FileName = filename;
                    row.AcknowledgeFileName = acknowledgeFilename;

                    row.Image.Save(filePath, ImageFormat.Jpeg);
                    ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                    #region SIGNATURE_WHITE_BACKGROUND
                    Bitmap bmp = new Bitmap(row.SignatureImage.Width, row.SignatureImage.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.DrawImage(row.SignatureImage, new Rectangle(new Point(), row.SignatureImage.Size), new Rectangle(new Point(), row.SignatureImage.Size), GraphicsUnit.Pixel);
                    }
                    bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    #endregion


                    string ftpUrl = AppConfig.AppSettings("FtpUrl");
                    if (ftpUrl != "")
                    {
                        using (var client = new WebClient())
                        {
                            //client.Credentials = new NetworkCredential("FTPAdmin", "Ftp1234");
                            client.UploadFile($"{ftpUrl}{filename}", WebRequestMethods.Ftp.UploadFile, filePath);
                            client.UploadFile($"{ftpUrl}{acknowledgeFilename}", WebRequestMethods.Ftp.UploadFile, filePath);
                        }
                    }
                }
            }

            SAPAccess sap = new SAPAccess();
            if (sap.Login())
            {
                foreach (var upload in uploads)
                {
                    string resultString = "";

                    var result = CreateDocument(upload, BoObjectTypes.oOrders);
                    string docEntry = "";
                    bool isSuccess = false;
                    resultString = result;
                    if (result.Contains("Successfully"))
                    {
                        SAPAccess.oCompany.GetNewObjectCode(out docEntry);
                        isSuccess = true;
                    }

                    CreateTransactionLogs(upload, result, isSuccess, docEntry);
                    UpdateToSyncUpload(upload);
                }

                foreach (var user in users)
                {
                    bool isSuccess = true;
                    var result = UpdateUser(user);
                    if (result.Contains("error"))
                    {
                        //result;
                        isSuccess = false;
                    }

                    CreateUserTransactionLog(result, user.EmpId, isSuccess);
                    UpdateToSyncUser(user);
                }
            }


        }

        public void CreateUserTransactionLog(string message, int empId, bool isSuccess)
        {
            UserTransactionLogModel model = new UserTransactionLogModel
            {
                CreateDate = DateTime.Now,
                EmpId = empId,
                IsSuccess = isSuccess,
                Message = message
            };

            db.UserTransactionLogs.Add(model);
            db.SaveChanges();
        }

        [HttpPost]
        [Route("GetActivity")]
        public MobileViewModel.ActivitiesViewModel GetActivities(JObject json)
        {
            int empId = Convert.ToInt32(json["EmpId"].ToString());
            var gasmeterActivities = GetGasMeterActivity(empId);
            var gastankActivities = GetGasTankActivity(empId);
            var result = new MobileViewModel.ActivitiesViewModel { Gasmeter = gasmeterActivities, Gastank = gastankActivities };
            //var jsonResult = JsonConvert.SerializeObject(result);

            return result;
        }


        [HttpGet]
        [Route("GetTenantList")]
        public List<MobileViewModel.ActivityViewModel> GetTenantList()
        {
            string query = $"SELECT DISTINCT T0.DocEntry, T0.U_TechCode AS 'TechCode',T3.U_TenantName AS 'Tenant',T3.U_CustGrp AS 'CustomerGroup',T3.DistNumber AS 'Serial' FROM[@TECHSKEDHEAD] T0 INNER JOIN[@TECHSKEDROW] T1 ON T0.Code = T1.Code LEFT JOIN OSRN T3 ON T0.Code = T3.U_Schedule ORDER BY T3.U_TenantName ASC";
            var ListOfTenants = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.ActivityViewModel
            {
                Serial = x["Serial"].ToString(),
                TenantName = x["Tenant"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                EmpId = Convert.ToInt32(x["TechCode"]),
            }).ToList();
            return ListOfTenants;
        }

        [HttpGet]
        [Route("GetTenantList2")]
        public List<MobileViewModel.ActivityViewModel> GetTenantList2(int empId)
        {
            string query = $"SELECT DISTINCT T0.DocEntry, T0.U_TechCode AS 'TechCode',T3.U_TenantName AS 'Tenant',T3.U_CustGrp AS 'CustomerGroup',T3.DistNumber AS 'Serial' FROM[@TECHSKEDHEAD] T0 INNER JOIN[@TECHSKEDROW] T1 ON T0.Code = T1.Code LEFT JOIN OSRN T3 ON T0.Code = T3.U_Schedule where T0.U_TechCode = '{empId}' ORDER BY T3.U_TenantName ASC";
            var ListOfTenants = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.ActivityViewModel
            {
                Serial = x["Serial"].ToString(),
                TenantName = x["Tenant"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                EmpId = Convert.ToInt32(x["TechCode"]),
            }).ToList();
            return ListOfTenants;
        }


        [HttpGet]
        [Route("GetTenantTankList")]
        public List<MobileViewModel.ActivityViewModel> GetTenantTankList()
        {
            string query = $"SELECT DISTINCT T0.DocEntry,T0.U_TechCode AS 'TechCode', T3.WhsCode as 'TankCode',T3.U_SerialNo as 'TankSerial',T3.WhsName as 'TankName' FROM [@TECHSKEDHEAD] T0 INNER JOIN[@TECHSKEDROW] T1 ON T0.Code = T1.Code LEFT JOIN OWHS T3 ON T0.Code = T3.U_TechSched where T0.U_SchedType = 'Gas Tank Reading' ORDER BY T3.WhsName ASC";
            var ListOfTenantsTanks = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.ActivityViewModel
            {
                TankName = x["TankName"].ToString(),
                TankNo = x["TankCode"].ToString(),
                TankSerial = x["TankSerial"].ToString(),
                EmpId = Convert.ToInt32(x["TechCode"]),
            }).ToList();
            return ListOfTenantsTanks;
        }

        [HttpGet]
        [Route("GetTenantTankList2")]
        public List<MobileViewModel.ActivityViewModel> GetTenantTankList2(int empId)
        {
            string query = $"SELECT DISTINCT T0.DocEntry,T0.U_TechCode AS 'TechCode', T3.WhsCode as 'TankCode',T3.U_SerialNo as 'TankSerial',T3.WhsName as 'TankName' FROM [@TECHSKEDHEAD] T0 INNER JOIN[@TECHSKEDROW] T1 ON T0.Code = T1.Code LEFT JOIN OWHS T3 ON T0.Code = T3.U_TechSched where T0.U_TechCode = '{empId}' ORDER BY T3.WhsName ASC";
            var ListOfTenantsTanks = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.ActivityViewModel
            {
                TankName = x["TankName"].ToString(),
                TankNo = x["TankCode"].ToString(),
                TankSerial = x["TankSerial"].ToString(),
                EmpId = Convert.ToInt32(x["TechCode"]),
            }).ToList();
            return ListOfTenantsTanks;
        }



        public List<MobileViewModel.ActivityViewModel> GetGasMeterActivity(int EmpId)
        {
            string query = $@"SELECT DISTINCT 
                        T0.Code,T0.DocEntry, T3.CardCode,
                        T0.Name AS 'Technician',
                        CASE WHEN T0.U_SchedType = 'Gas Meter Reading' THEN 'Gas Meter Reading' ELSE 'Gas Tank Reading' END SchedType,
                        T0.U_StoreCode,
                        T3.CardName AS 'Description',
                        T3.U_Branch AS 'ForeignName',
                        T2.U_TenantName AS 'Tenant',
                        T2.U_CustGrp AS 'CustomerGroup',
                        T2.ItemCode,
                        T2.ItemName,
                        T2.MnfSerial AS 'Serial',
                        T0.CreateDate 
                        FROM [@TECHSKEDHEAD] T0 
                        INNER JOIN [@TECHSKEDROW] T1 
                        ON T0.Code = T1.Code 
                        INNER JOIN OSRN T2
						ON T0.Code = T2.U_Schedule
						INNER JOIN OCRD T3 
                        ON convert(nvarchar(500),T2.Notes) = T3.CardCode
                        WHERE T0.U_SchedType = 'Gas Meter Reading' AND T0.U_TechCode = {EmpId} AND (T1.U_Day = '{DateTime.Now.Day}' OR T0.U_WeekDate = '{DateTime.Now.ToString("dddd")}') ORDER BY Tenant Asc";
            var Activities = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.ActivityViewModel
            {

                CardCode = x["CardCode"].ToString(),
                CardName = x["ForeignName"].ToString(),
                TenantName = x["Tenant"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                Serial = x["Serial"].ToString(),
                //DayOfMonth = Convert.ToInt32(x["DayInMonth"].ToString()),
                //EndType = x["EndType"].ToString(),
                StoreCode = x["U_StoreCode"].ToString(),
                SchedType = x["SchedType"].ToString(),
                EmpId = Convert.ToInt32(x["Code"].ToString()),
                EndDate = Convert.ToDateTime(x["CreateDate"].ToString()),
                StartDate = DateTime.Now,
                ActId = Convert.ToInt32(x["DocEntry"].ToString()),
            }).OrderByDescending(x => x.StartDate).ToList();

            return Activities;
        }

        public List<MobileViewModel.ActivityViewModel> GetGasTankActivity(int EmpId)
        {
            //string query = $@"declare @day Date = GETDATE(); 
            //                 select 
            //                 T1.CardCode,T1.Action,
            //                 T1.CntctType,
            //                 T1.AttendEmpl,
            //                 T1.Recontact,
            //                 T1.BeginTime,
            //                 T1.endDate,
            //                 T1.ENDTime,
            //                 T1.Recurpat,
            //                 T1.Interval,
            //                 isnull(T1.DayInMonth,0) as DayInMonth,
            //                 OC.CardName,T1.ClgCode,T1.EndType

            //                 from OCLG T1
            //                 inner join OCRD OC on T1.CardCode = OC.CardCode
            //                 Where (Recontact <= @day)
            //                 and Recurpat = 'D'
            //                 and AttendEmpl = {EmpId}   
            //                    order by ClgCode desc
            //                  ";
            string query = $@"  SELECT DISTINCT T0.DocEntry, T4.CardCode,
                        T0.Code,
                        T0.Name AS 'Technician',
                        CASE WHEN T0.U_SchedType = 'Gas Meter Reading' THEN 'Gas Meter Reading' ELSE 'Gas Tank Reading' END SchedType,
                        T0.U_StoreCode,
                        T2.WhsName AS 'Description',
                        T4.U_Branch AS 'ForeignName',
                        T3.U_TenantName AS 'Tenant',
                        T3.U_CustGrp AS 'CustomerGroup',
                        T3.ItemCode,
                        T3.ItemName,
                        T2.U_SerialNo AS 'Serial',
                        T0.CreateDate 
                        FROM [@TECHSKEDHEAD] T0 
                        INNER JOIN [@TECHSKEDROW] T1 
                        ON T0.Code = T1.Code 
                        INNER JOIN OWHS T2 
                        ON T0.Code = T2.U_TechSched 
                        LEFT JOIN OSRN T3 ON T0.Code = T3.U_Schedule
                        INNER JOIN OCRD T4 ON T2.U_Store = T4.CardCode
                        WHERE T0.U_SchedType = 'Gas Tank Reading' AND (T1.U_Day = '{DateTime.Now.Day}' OR T0.U_WeekDate = '{DateTime.Now.ToString("dddd")}')  AND T0.U_TechCode = {EmpId} ORDER BY T3.U_TenantName ASC";
            var Activities = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.ActivityViewModel
            {

                CardCode = x["CardCode"].ToString(),
                CardName = x["ForeignName"].ToString(),
                StoreCode = x["U_StoreCode"].ToString(),
                Serial = x["Serial"].ToString(),
                SchedType = x["SchedType"].ToString(),
                // EndType = x["EndType"].ToString(),
                //DayOfMonth = Convert.ToInt32(x["DayInMonth"].ToString()),
                TenantName = x["Tenant"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                EmpId = Convert.ToInt32(x["Code"].ToString()),
                EndDate = Convert.ToDateTime(x["CreateDate"].ToString()),
                StartDate = DateTime.Now,
                ActId = Convert.ToInt32(x["DocEntry"].ToString()),
            }).OrderByDescending(x => x.StartDate).ToList();

            var gastankActivities = new List<MobileViewModel.ActivityViewModel>();
            foreach (var activity in Activities)
            {
                //           query = $@"SELECT T1.[ItemCode], T1.[SysNumber] as SysSerial, T1.[MnfSerial], T1.[DistNumber] as IntrSerial, T2.[CardName],T0.[WhsCode]
                //               FROM[dbo].[OSRQ] T0
                //               inner join OSRN T1 ON T0.[MdAbsEntry] = T1.AbsEntry
                //inner join OCRD T2 ON T1.[DistNumber] = T2.[CardCode]
                //               WHERE   
                // T1.[MnfSerial] = ('{activity.CardCode}')
                //AND T0.[Quantity] <> (0)";
                //           var serials = sql.GetData(query, sql.GetConnection("SAP"))?.AsEnumerable()?.ToList()?.Select(x => x["WhsCode"].ToString())?.ToList() ?? new List<string>();

                //           foreach (var serial in serials)
                //           {
                // string query3 = $@"select b.WhsCode, b.U_TankNum from OCRD as a inner join OWHS as b on a.U_Warehouse = b.WhsCode where b.WhsCode = '{activity.Serial}'";

                string query3 = $@"	select * from  OWHS  where U_SerialNo = '{activity.Serial}'";
                var TankNumber = sql.GetData(query3, sql.GetConnection("SAP"))?.AsEnumerable()?.ToList()?.Select(x => x["U_TankNum"].ToString())?.ToList() ?? new List<string>();
                string num = "";
                foreach (var row in TankNumber)
                {
                    num = row;
                };

                gastankActivities.Add(new MobileViewModel.ActivityViewModel
                {
                    ActId = activity.ActId,
                    CardCode = activity.CardCode,
                    // WhsCode = activity.Serial,
                    CardName = activity.CardName,
                    EmpId = activity.EmpId,
                    EndDate = activity.EndDate,
                    //EndType = activity.EndType,
                    StartDate = activity.StartDate,
                    StoreCode = activity.StoreCode,
                    SchedType = activity.SchedType,
                    Serial = activity.Serial,
                    TankNo = num
                });
                //    }
            }

            return gastankActivities;
        }

        public MobileViewModel.SerialConversionViewModel GetSerialConversion(string CardCode, double MeterReading)
        {
            string ItemCode = AppConfig.AppSettings("GasMeterCode");

            //string q = $@"SELECT DISTINCT ItemCode FROM OSRN WHERE MnfSerial = '{CardCode}'";
            //var item = sql.GetData(q, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();
            //string query = $"select DistNumber,Location,U_InvOUM from OSRN where DistNumber = '{CardCode}'";
            //string query = $@"select T0.ItemCode, T0.ItemName, T1.AltQty, UO.UomCode, T1.BaseQty,
            //                  (select UomEntry from OUOM where UomCode = OS.U_InvOUM) as BaseUOMEntry, 
            //                  (select UomCode from OUOM where UomCode = OS.U_InvOUM) as BaseUOMCode, OS.DistNumber,OS.U_InvOUM from OITM T0
            //                  inner join UGP1 T1 on T0.UgpEntry = T1.UgpEntry
            //                  inner join OUOM UO on T1.UomEntry = UO.UomEntry
            //                  inner join OSRN OS on UO.UomCode = OS.Location
            //                  where T0.ItemCode = 'TRA-00010' and OS.DistNumber = '{CardCode}'";

            string query = $@"EXEC sp_usr_GetSerialConversion @ItemCode = '{ItemCode}', @DistNumber = '{CardCode}', @meterReading = {MeterReading}; ";

            var Conversion = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().Select(x => new MobileViewModel.SerialConversionViewModel
            {
                AltQty = Convert.ToDouble(x["AltQty"].ToString()),
                BaseQty = Convert.ToDouble(x["BaseQty"].ToString()),
                Quantity = Convert.ToDouble(x["Quantity"].ToString()),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                BillingUom = x["UomCode"].ToString(),
                BaseUom = x["BaseUOMCode"].ToString(),
                InventoryUom = x["U_InvUOM"].ToString(),
                SerialNumber = x["DistNumber"].ToString(),
                UomEntry = Convert.ToInt32(x["UOMEntry"].ToString()),
                Warehouse = GetWarehouseBySerial(CardCode),
            }).FirstOrDefault();

            return Conversion;
        }


        public string GetWarehouseBySerial(string serial)
        {
            string warehouse = $@"SELECT	
				a.WhsCode
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            var item = sql.GetData(warehouse, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();
            return item;
        }

        public void UpdateToSyncUpload(MobileViewModel.MarketingDocumentViewModel viewModel)
        {
            var model = db.SyncUploads.Find(viewModel.Id);
            model.IsSync = true;
            db.Entry(model).State = EntityState.Modified;
            db.SaveChanges();
        }

        public void UpdateToSyncUser(MobileViewModel.UserViewModel viewModel)
        {
            var model = db.SyncUploads.Find(viewModel.Id);
            model.IsSync = true;
            db.Entry(model).State = EntityState.Modified;
            db.SaveChanges();
        }

        [HttpPost]
        [Route("UploadGasTank")]
        public string UploadGasTank(JObject json)
        {
            string returnString = "";

            MobileViewModel.GasTankViewModel viewmodel = new MobileViewModel.GasTankViewModel
            {
                AssignedTechnician = json["AssignedTechnician"].ToString(),
                Id = Convert.ToInt32(json["Id"].ToString()),
                ReadDate = Convert.ToDateTime(json["ReadDate"].ToString()),
                Reading = json["Reading"].ToString(),
                Serial = json["Serial"].ToString(),
                //ToSync = Convert.ToBoolean(json["ToSync"].ToString()),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
                Image = Convert.FromBase64String(json["Image"].ToString()),
                Signature = Convert.FromBase64String(json["Signature"].ToString())
            };
            if (viewmodel != null)
            {
                Image img = (Bitmap)((new ImageConverter()).ConvertFrom(viewmodel.Image));
                Image sig = (Bitmap)((new ImageConverter()).ConvertFrom(viewmodel.Signature));
                string filename = $"GI-{viewmodel.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                string acknowledgeFilename = $"GS-{viewmodel.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
                var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
                string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");
                var filePath = Path.Combine(gasMeterDirectory, filename);
                var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                viewmodel.ImagePath = filename;
                viewmodel.AcknowledgeImagePath = acknowledgeFilename;

                img.Save(filePath, ImageFormat.Jpeg);
                ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                #region SIGNATURE_WHITE_BACKGROUND
                Bitmap bmp = new Bitmap(sig.Width, sig.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawImage(sig, new Rectangle(new Point(), sig.Size), new Rectangle(new Point(), sig.Size), GraphicsUnit.Pixel);
                }
                bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                #endregion
            }

            try
            {
                GasTankModel model = new GasTankModel
                {
                    AssignedTechnician = viewmodel.AssignedTechnician,
                    CreateDate = DateTime.Now,
                    EmpId = viewmodel.EmpId,
                    ReadDate = viewmodel.ReadDate,
                    Reading = viewmodel.Reading,
                    Serial = viewmodel.Serial,
                    ToSync = false,
                    //Image = viewmodel.Image,
                    //Signature = viewmodel.Signature,
                    ImagePath = viewmodel.ImagePath,
                    AcknowledgeImagePath = viewmodel.AcknowledgeImagePath,
                };
                db.GasTanks.Add(model);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                returnString = $"Error: {ex.Message}";
            }

            return returnString;
        }


        [HttpPost]
        [Route("UploadTruckMeter")]
        public string UploadTruckMeter(JObject json)
        {
            string returnString = "";

            MobileViewModel.TruckMeterViewModel viewmodel = new MobileViewModel.TruckMeterViewModel
            {
                AssignedTechnician = json["AssignedTechnician"].ToString(),
                Id = Convert.ToInt32(json["Id"].ToString()),
                ReadDate = Convert.ToDateTime(json["ReadDate"].ToString()),
                Reading = json["Reading"].ToString(),
                TruckReading = json["TruckReading"].ToString(),
                Serial = json["Serial"].ToString(),
                //ToSync = Convert.ToBoolean(json["ToSync"].ToString()),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
                Image = Convert.FromBase64String(json["Image"].ToString()),
                ImageTruck = Convert.FromBase64String(json["ImageTruck"].ToString()),
                TankQRCode = json["TankQRCode"].ToString(),
                Signature = Convert.FromBase64String(json["Signature"].ToString()),
                Supplier = json["Supplier"].ToString(),
                DrNumber = json["DrNumber"].ToString(),
            };

            try
            {
                if (viewmodel != null)
                {
                    Image img = (Bitmap)((new ImageConverter()).ConvertFrom(viewmodel.Image));
                    Image sig = (Bitmap)((new ImageConverter()).ConvertFrom(viewmodel.Signature));
                    string filename = $"TI-{viewmodel.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                    string acknowledgeFilename = $"TS-{viewmodel.Serial}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                    var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
                    var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
                    string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                    string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");
                    var filePath = Path.Combine(gasMeterDirectory, filename);
                    var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                    viewmodel.ImagePath = filename;
                    viewmodel.AcknowledgeImagePath = acknowledgeFilename;

                    img.Save(filePath, ImageFormat.Jpeg);
                    ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                    #region SIGNATURE_WHITE_BACKGROUND
                    Bitmap bmp = new Bitmap(sig.Width, sig.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.DrawImage(sig, new Rectangle(new Point(), sig.Size), new Rectangle(new Point(), sig.Size), GraphicsUnit.Pixel);
                    }
                    bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    #endregion
                }

                TruckMeterModel model = new TruckMeterModel
                {
                    AssignedTechnician = viewmodel.AssignedTechnician,
                    CreateDate = DateTime.Now,
                    EmpId = viewmodel.EmpId,
                    ReadDate = viewmodel.ReadDate,
                    Reading = viewmodel.Reading,
                    Serial = viewmodel.Serial,
                    ToSync = false,
                    //Image = viewmodel.Image,
                    //Signature = viewmodel.Signature,
                    DrNumber = viewmodel.DrNumber,
                    Supplier = viewmodel.Supplier,
                    TruckImage = viewmodel.ImageTruck,
                    TruckReading = viewmodel.TruckReading,
                    Tank = viewmodel.TankQRCode,
                    ImagePath = viewmodel.ImagePath,
                    AcknowledgeImagePath = viewmodel.AcknowledgeImagePath,
                };
                db.TruckMeters.Add(model);
                db.SaveChanges();


            }
            catch (Exception ex)
            {
                returnString = $"Error: {ex.Message}";
            }

            return returnString;
        }


        [HttpPost]
        [Route("PostSO")]
        public string PostSO(JObject json)
        {
            MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel
            {
                AssignedTechnician = json["Assigne-dTechnician"].ToString(),
                CardCode = json["CardCode"].ToString(),
                CardName = json["CardName"].ToString(),
                Method = json["Method"].ToString(),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
                //ScannedDate = Convert.ToDateTime(json["ReadDate"].ToString()),
                ReadingType = "Scanned",
                ScannedDate = json["ReadDate"].ToString(),
                Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
                {
                    new MobileViewModel.MarketingDocumentRowViewModel
                    {
                        ImageArray = Convert.FromBase64String(json["Image"].ToString()),
                        SignatureImageArray = Convert.FromBase64String(json["Signature"].ToString()),
                        ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        Meter = json["MeterReading"].ToString(),
                        Price = 0,
                    }
                }
            };


            string meterReading = "";
            var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            foreach (var row in viewModel.Rows)
            {
                meterReading = row.Meter;
                double meterDouble = Convert.ToDouble(row.Meter);
                var serialConversion = GetSerialConversion(viewModel.CardCode, meterDouble);
                row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
                row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
                row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
                row.Warehouse = GetWarehouseBySerial(viewModel.CardCode);
                row.Meter = meterReading;
                

                row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

                string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

                CreateDirectory(gasMeterDirectory);
                CreateDirectory(acknowledgementDirectory);

                string filename = $"M-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                string acknowledgeFilename = $"A-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                var filePath = Path.Combine(gasMeterDirectory, filename);
                var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                row.ImagePath = filePath;
                row.AcknowledgeImagePath = acknowledgeFilePath;

                row.FileName = filename;
                row.AcknowledgeFileName = acknowledgeFilename;

                row.Image.Save(filePath, ImageFormat.Jpeg);
                ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                #region SIGNATURE_WHITE_BACKGROUND
                Bitmap bmp = new Bitmap(row.SignatureImage.Width, row.SignatureImage.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawImage(row.SignatureImage, new Rectangle(new Point(), row.SignatureImage.Size), new Rectangle(new Point(), row.SignatureImage.Size), GraphicsUnit.Pixel);
                }
                bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                #endregion

                //string ftpUrl = AppConfig.AppSettings("FtpUrl");
                //if (ftpUrl != "")
                //{
                //    using (var client = new WebClient())
                //    {
                //        //client.Credentials = new NetworkCredential("FTPAdmin", "Ftp1234");
                //        client.UploadFile($"{ftpUrl}{filename}", WebRequestMethods.Ftp.UploadFile, filePath);
                //        client.UploadFile($"{ftpUrl}{acknowledgeFilename}", WebRequestMethods.Ftp.UploadFile, filePath);
                //    }
                //}
            }
            string resultString = "";
            //SAPAccess sap = new SAPAccess();
            //if (sap.Login())
            //{
            //var result = CreateDocument2(viewModel, BoObjectTypes.oOrders, meterReading);
            var result = "Posted Successfully";
            string docEntry = "";
            //bool isSuccess = false;
            bool isSuccess = true;
            resultString = result;

            //if (result.Contains("Successfully"))
            //{
            //    SAPAccess.oCompany.GetNewObjectCode(out docEntry);
            //    isSuccess = true;
            //}
            //CreateTransactionLogs(viewModel, result, isSuccess, docEntry);
            // }
            return resultString;
        }

        [HttpPost]
        [Route("PostSO2")]
        public string PostSO2(JObject json)
        {   
 
        MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel
            {
                AssignedTechnician = json["AssignedTechnician"].ToString(),
                CardCode = json["CardCode"].ToString(),
                CardName = json["CardName"].ToString(),
                Method = json["Method"].ToString(),
                Remarks = json["Remarks"].ToString(),
                ReadingType = json["ReadingType"].ToString(),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
                //ScannedDate = Convert.ToDateTime(json["ReadDate"].ToString()).ToString(),
                ScannedDate = json["ReadDate"].ToString(),

                Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
                {
                    new MobileViewModel.MarketingDocumentRowViewModel
                    {
                        ImageArray = Convert.FromBase64String(json["Image"].ToString()),
                        SignatureImageArray = Convert.FromBase64String(json["Signature"].ToString()),
                        ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        Meter = json["MeterReading"].ToString(),
                        Price = 0,
                    }
                }
            };

            string resultString = "";
            string meterReading = "";
            var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            foreach (var row in viewModel.Rows)
            {
                meterReading = row.Meter.ToString();
                double meterDouble = Convert.ToDouble(row.Meter.ToString());
                var serialConversion = GetSerialConversion(viewModel.CardCode.ToString(), meterDouble);
                row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
                row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
                row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
                row.Warehouse = serialConversion.Warehouse.ToString();//GetWarehouseBySerial(viewModel.CardCode);
                row.Project = GetProjectBySerial(viewModel.CardCode);
                row.BusinessUnit = GetBusinessUnitBySerial(viewModel.CardCode);
                row.Department = GetDepartmemtBySerial(viewModel.CardCode);
                row.Meter = meterReading.ToString();
                //\\192.168.2.12\technical\CONSULTANTS\nitullano_d

                row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

                string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

                CreateDirectory(gasMeterDirectory);
                CreateDirectory(acknowledgementDirectory);

                string filename = $"M-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                string acknowledgeFilename = $"A-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                var filePath = Path.Combine(gasMeterDirectory, filename);
                var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                row.ImagePath = filePath.ToString();
                row.AcknowledgeImagePath = acknowledgeFilePath.ToString();

                row.FileName = filename;
                row.AcknowledgeFileName = acknowledgeFilename.ToString();

                row.Image.Save(filePath, ImageFormat.Jpeg);
                ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                #region SIGNATURE_WHITE_BACKGROUND
                Bitmap bmp = new Bitmap(row.SignatureImage.Width, row.SignatureImage.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawImage(row.SignatureImage, new Rectangle(new Point(), row.SignatureImage.Size), new Rectangle(new Point(), row.SignatureImage.Size), GraphicsUnit.Pixel);
                }
                bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                #endregion

                viewModel.FileName = acknowledgeFilename;
                viewModel.FilePath = acknowledgeFilePath;


                //string ftpUrl = AppConfig.AppSettings("FtpUrl");
                //if (ftpUrl != "")
                //{
                //    using (var client = new WebClient())
                //    {
                //        //client.Credentials = new NetworkCredential("FTPAdmin", "Ftp1234");
                //        client.UploadFile($"{ftpUrl}{filename}", WebRequestMethods.Ftp.UploadFile, filePath);
                //        client.UploadFile($"{ftpUrl}{acknowledgeFilename}", WebRequestMethods.Ftp.UploadFile, filePath);
                //    }
                //}
            }

            SAPAccess sap = new SAPAccess();
            if (sap.Login())
            {
                var result = CreateDocument2(viewModel, BoObjectTypes.oOrders, meterReading);
                //var result = "Posted Successfully";
                string docEntry = "";
                bool isSuccess = false;
                //bool isSuccess = true;
                resultString = result;

                if (result.Contains("Successfully"))
                {
                    SAPAccess.oCompany.GetNewObjectCode(out docEntry);
                    isSuccess = true;
                   
                }
                CreateTransactionLogs(viewModel, result, isSuccess, docEntry);
            }
            else
            {
                return "Failed to connect in SAP.";
            }
            return resultString;
        }



        public string GetProjectBySerial(string serial)
        {
            string project = $@"SELECT	
				a.Project
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            var item = sql.GetData(project, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();
            return item;
        }

        public string GetBusinessUnitBySerial(string serial)
        {
            string Business = $@"SELECT	
				a.OcrCode
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            var item = sql.GetData(Business, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();
            return item;
        }

        public string GetDepartmemtBySerial(string serial)
        {
            string department = $@"SELECT	
				a.OcrCode2
				FROM IGN1 a
					inner join OIGN b on a.DocEntry= b.docentry
					inner join OITL c on a.DocEntry = c.ApplyEntry and a.LineNum = c.ApplyLine and c.ApplyType = '59'
					inner join ITL1 d on c.LogEntry = d.LogEntry
					inner join OSRN e on d.Itemcode = e.itemcode and d.MdAbsEntry = e.AbsEntry 
						Where e.MnfSerial = '{serial}'";
            var item = sql.GetData(department, sql.GetConnection("SAP")).Rows[0].ItemArray[0].ToString();
            return item;
        }


        [HttpPost]
        [Route("PostSO3")]
        public string PostSO3(JObject json)
        {
            var scandate = json.Properties().Where(x=>x.Name == "ScanDate").Select(x => x.Value).FirstOrDefault() == null ? 
                            DateTime.Now : DateTime.ParseExact(Convert.ToDateTime(json["ScanDate"].ToString()).ToString("dd/MM/yyyy"), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            var nf_status = json.Properties().Where(x => x.Name == "Status").Select(x => x.Value).FirstOrDefault() == null ? "" : json["Status"].ToString();
            var nf_tech = json.Properties().Where(x => x.Name == "Technician").Select(x => x.Value).FirstOrDefault() == null ? "" : json["Technician"].ToString();
            var nf_tenant = json.Properties().Where(x => x.Name == "TenantRep").Select(x => x.Value).FirstOrDefault() == null ? "" : json["TenantRep"].ToString();

            MobileViewModel.MarketingDocumentViewModel viewModel = new MobileViewModel.MarketingDocumentViewModel
            {
                AssignedTechnician = json["AssignedTechnician"].ToString(),
                CardCode = json["CardCode"].ToString(),
                CardName = json["CardName"].ToString(),
                Method = json["Method"].ToString(),
                Remarks = json["Remarks"].ToString(),
                ReadingType = json["ReadingType"].ToString(),
                EmpId = Convert.ToInt32(json["EmpId"].ToString()),
                ScannedDate = Convert.ToDateTime(json["ReadDate"].ToString()).ToString("dd/MM/yyyy hh:mm:ss tt"),
                //ScannedDate = json["ReadDate"].ToString(),
                //new fields -epi
                Status = nf_status,
                Technician = nf_tech,
                TenantRep = nf_tenant,
                ScanDate = scandate,

                Rows = new List<MobileViewModel.MarketingDocumentRowViewModel>()
                {
                    new MobileViewModel.MarketingDocumentRowViewModel
                    {
                        ImageArray = Convert.FromBase64String(json["Image"].ToString()),
                        SignatureImageArray = Convert.FromBase64String(json["Signature"].ToString()),
                        ItemCode = AppConfig.AppSettings("GasMeterCode"),
                        Meter = json["MeterReading"].ToString(),
                        Price = 0,
                    }
                }
            };

            string resultString = "";
            string meterReading = "";
            var gasMeterPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            var AcknowledgementPath = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "Acknowledgement(GasMeter)").FirstOrDefault()?.Value ?? "~/UploadedFiles/";
            foreach (var row in viewModel.Rows)
            {
                meterReading = row.Meter;
                double meterDouble = Convert.ToDouble(row.Meter);
                var serialConversion = GetSerialConversion(viewModel.CardCode, meterDouble);
                row.Uom = serialConversion != null ? serialConversion.BillingUom : "";
                row.UomEntry = serialConversion != null ? serialConversion.UomEntry : 1;
                row.Quantity = serialConversion != null ? serialConversion.Quantity : 1;
                row.Warehouse = GetWarehouseBySerial(viewModel.CardCode);
                row.Meter = meterReading;
                

                row.Image = (Bitmap)((new ImageConverter()).ConvertFrom(row.ImageArray));
                row.SignatureImage = (Bitmap)((new ImageConverter()).ConvertFrom(row.SignatureImageArray));

                string gasMeterDirectory = HttpContext.Current.Server.MapPath($@"{gasMeterPath}");
                string acknowledgementDirectory = HttpContext.Current.Server.MapPath($@"{AcknowledgementPath}");

                CreateDirectory(gasMeterDirectory);
                CreateDirectory(acknowledgementDirectory);

                string filename = $"M-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";
                string acknowledgeFilename = $"A-{viewModel.CardCode}-{DateTime.Now.ToString("MMddyyyy-HHmmss")}.jpg";

                var filePath = Path.Combine(gasMeterDirectory, filename);
                var acknowledgeFilePath = Path.Combine(acknowledgementDirectory, acknowledgeFilename);

                row.ImagePath = filePath;
                row.AcknowledgeImagePath = acknowledgeFilePath;

                row.FileName = filename;
                row.AcknowledgeFileName = acknowledgeFilename;

                row.Image.Save(filePath, ImageFormat.Jpeg);
                ////row.SignatureImage.Save(acknowledgeFilePath, ImageFormat.Jpeg);

                #region SIGNATURE_WHITE_BACKGROUND
                Bitmap bmp = new Bitmap(row.SignatureImage.Width, row.SignatureImage.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    g.DrawImage(row.SignatureImage, new Rectangle(new Point(), row.SignatureImage.Size), new Rectangle(new Point(), row.SignatureImage.Size), GraphicsUnit.Pixel);
                }
                bmp.Save(acknowledgeFilePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                #endregion
            }

            var result = CreateTransactionLogs(viewModel, "Posted Successfully.", true, "");
            resultString = result;
            return resultString;
        }



    }
}
