using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using iCapPortal.Helpers;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace iCapPortal.Services
{
    public class HomeServices : IHomeRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public SAPAccess sap = new SAPAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ScheduledVisitViewModel GetLogs()
        {

            var model = new ScheduledVisitViewModel();
            //model.SchedVisits = new List<ScheduledVisitViewModel.SchedVisit>();
            //var clgCodes = sql.GetData(query.GetActivities('M'), sql.GetConnection("SAP"))?
            //                     .AsEnumerable()?
            //                     .ToList()?
            //                     .Select(x => Convert.ToInt32(x["ClgCode"].ToString()))
            //                     .ToList() ?? new List<int>();
            var SchedVisits = new List<ScheduledVisitViewModel.TechSchedule>();
            //foreach (var clgCode in clgCodes)
            //{
            //    //model.SchedVisits = sql.GetData(query.GetSchedVisits(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new ScheduledVisitViewModel.SchedVisit
            //    //model.SchedVisits = sql.GetData(query.GetSchedVisitsSAP(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.SchedVisit
            //    var schedVisits = sql.GetData(query.GetActivityWithSO(clgCode), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.SchedVisit
            //    {
            //        Id = Convert.ToInt32(x["Id"].ToString()),
            //        Branch = x["Branch"].ToString(),
            //        CardCode = x["CardCode"].ToString(),
            //        CardName = x["CardName"].ToString(),
            //        Status = x["Status"].ToString(),
            //        Personnel = x["Personnel"].ToString(),
            //        //ScheduledDate = x["ScheduledDate"].ToString(),
            //        //Method = x["Method"].ToString(),
            //        Meter = x["Meter"].ToString(),
            //        UoM = x["UoM"].ToString(),
            //        //ImgAcknowledgement = x["Acknowledgement"].ToString(),
            //        //ImgMeter = x["Meter"].ToString(),
            //        //ImgPressure = x["Pressure"].ToString(),
            //        //ImgTemperature = x["Temperature"].ToString(),
            //        ReadDate = Convert.ToDateTime(x["ReadDate"].ToString()).ToString("MMMM dd yyyy"),
            //        StartDate = Convert.ToDateTime(x["StartDate"].ToString()).ToString("MMMM dd yyyy"),
            //        EndDate = Convert.ToDateTime(x["EndDate"].ToString()).ToString("MMMM dd yyyy"),
            //        EndType = x["EndType"].ToString(),
            //        ClgCode = Convert.ToInt32(x["ClgCode"].ToString()),
            //    }).ToList();

            //    SchedVisits.AddRange(schedVisits);


            //}
            //var clgCodeNoSo = clgCodes.Except(SchedVisits.Select(x => x.ClgCode).ToList()).ToList();
            //foreach (var clgCode in clgCodeNoSo)
            //{
            //    var schedVisits = sql.GetData(query.GetActivityWithoutSO(clgCode), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.SchedVisit
            //    {
            //        Id = 0,
            //        Branch = x["Branch"].ToString(),
            //        CardCode = x["CardCode"].ToString(),
            //        CardName = x["CardName"].ToString(),
            //        Status = "Pending",
            //        Personnel = x["Personnel"].ToString(),
            //        //ScheduledDate = x["ScheduledDate"].ToString(),
            //        //Method = x["Method"].ToString(),
            //        Meter = null,
            //        UoM = x["UoM"].ToString(),
            //        //ImgAcknowledgement = x["Acknowledgement"].ToString(),
            //        //ImgMeter = x["Meter"].ToString(),
            //        //ImgPressure = x["Pressure"].ToString(),
            //        //ImgTemperature = x["Temperature"].ToString(),
            //        ReadDate = Convert.ToDateTime(x["StartDate"].ToString()).ToString("MMMM dd yyyy"),
            //        StartDate = Convert.ToDateTime(x["StartDate"].ToString()).ToString("MMMM dd yyyy"),
            //        EndDate = Convert.ToDateTime(x["EndDate"].ToString()).ToString("MMMM dd yyyy"),
            //        EndType = x["EndType"].ToString(),
            //        ClgCode = Convert.ToInt32(x["ClgCode"].ToString()),
            //    }).ToList();
            //    SchedVisits.AddRange(schedVisits);

            //}

            //var Activities = SchedVisits.GroupBy(x => x.ClgCode, (key, item) => new { Key = key, Items = item.ToList() }).ToList();

            //foreach (var activity in Activities)
            //{
            //    var item = activity.Items.FirstOrDefault();
            //    var readDates = activity.Items.Select(x => Convert.ToDateTime(x.ReadDate).Date).ToList();

            //    var startDate = Convert.ToDateTime(item.StartDate).Date;

            //    //var endDate = item.EndType == "N" ? DateTime.Now.Date : Convert.ToDateTime(item.EndDate).Date;
            //    var endDate = Convert.ToDateTime(item.EndDate).Date;

            //    var dates = DateHelpers.GetDateRange(startDate, endDate).ToList();
            //    //dates = dates.Except(readDates).ToList();
            //    List<DateTime> visitDates = new List<DateTime>();
            //    foreach (var readDate in readDates)
            //    {
            //        visitDates = dates.Where(x => (x.Month == readDate.Month && x.Year == readDate.Year)).ToList();
            //        dates = dates.Except(visitDates).ToList();
            //    }
            //    foreach (var date in dates)
            //    {
            //        var schedVisit = new ScheduledVisitViewModel.SchedVisit
            //        {
            //            Branch = item.Branch,
            //            CardCode = item.CardCode,
            //            CardName = item.CardName,
            //            ClgCode = item.ClgCode,
            //            EndDate = item.EndDate,
            //            EndType = item.EndType,
            //            Id = 0,
            //            Personnel = item.Personnel,
            //            UoM = item.UoM,
            //            Status = "Pending",
            //            ReadDate = date.ToString("MMMM dd yyyy"),
            //            StartDate = item.StartDate,

            //        };

            //        SchedVisits.Add(schedVisit);
            //    }

            //}
            //model.TechSchedules = sql.GetData(query.GetSchedule(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.TechSchedule
            //{
            //    StoreCode = x["U_StoreCode"].ToString(),
            //    Description = x["Description"].ToString(),
            //    SchedType = x["SchedType"].ToString(),
            //    ForeignName = x["ForeignName"].ToString(),
            //    CustomerGroup = x["CustomerGroup"].ToString(),
            //    Tenant = x["Tenant"].ToString(),
            //    ItemCode = x["ItemCode"].ToString(),
            //    ItemName = x["ItemName"].ToString(),
            //    Serial = x["Serial"].ToString(),
            //    Technician = x["Technician"].ToString(),
            //    //SchedDate = DateTime.Now.Date.ToString("MM/dd/yyyy"),
            //    //CreateDate = x["CreateDate"].ToString(),
            //    Status = "Pending",

            //}).ToList();

            var item2 = new List<ScheduledVisitViewModel.ListOfSites>();

            //model.AllListOfSites = sql.GetData(query.GetAllSites(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.ListOfSites
            //{
            //    Branch = x["Branch"].ToString(),
            //    Transacted = x["Transacted"].ToString(),
            //    NoOfTenants = x["TotalNoOfTenants"].ToString(),
            //    Consumptions = x["Consumption"].ToString() + " " + "KG",
            //}).ToList();


            //model.AllListOfSites = item2.Select(x => new ScheduledVisitViewModel.ListOfSites
            //{
            //    Branch = x.Branch,
            //    Transacted = GetTransacted(x.Branch), 
            //    NoOfTenants = x.NoOfTenants,
            //    Consumptions = GetConsumption(x.Branch), //x["ForeignName"].ToString(),
            //}).ToList();



            //model.TechSchedules.AsEnumerable()
            //      .Where(y => db.TransactionLogs.AsEnumerable().Where(x => x.CardCode == y.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any() && y.SchedType.ToLower().Contains("tank"))
            //      .Select(x => { x.Status = "Done"; return x; });

            //model.TechSchedules.AsEnumerable()
            //     .Where(y => db.GasTanks.AsEnumerable().Where(x => x.Serial == y.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any() && y.SchedType.ToLower().Contains("meter"))
            //     .Select(x => { x.Status = "Done"; return x; });


            //foreach (var row in model.TechSchedules)
            //{
            //    if (!row.SchedType.ToLower().Contains("tank"))
            //    {
            //        //if (db.TransactionLogs.AsEnumerable().Where(x => x.CardCode == row.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any())
            //        //{
            //            row.Status = "Done";
            //            //SchedVisits.Add(row);

            //      //  }
            //        SchedVisits.Add(row);


            //    }
            //    else
            //    {
            //        //if (db.GasTanks.AsEnumerable().Where(x => x.Serial == row.Serial && x.ReadDate.Date == DateTime.Now.Date).Any())
            //        //{
            //        row.Status = "Done";
            //        //}
            //        SchedVisits.Add(row);
            //    }
            //}

            //NO OF PENDING READINGS
            //model.Unsynced = sql.GetData(query.GetUnsyncedCountSAP(), sql.GetConnection("SAP")).AsEnumerable().Select(x => x["count"].ToString()).FirstOrDefault();
            //model.Unsynced = model.TechSchedules.Where(x => x.Status.ToLower() == "pending").Count().ToString();

            //model.CriticalTanks = GetCriticalTanks();


            //CRITICAL TANK
            model.Synced = sql.GetData(query.GetCriticalTank(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => x["count"].ToString()).FirstOrDefault();
            //model.Synced = model.CriticalTanks.Where(x => x.IsCritical).ToList().Count().ToString();

            //model.TransCount = sql.GetData(query.GetTransactionCount(), sql.GetConnection("SAP"))?
            //                  .AsEnumerable()?
            //                  .Select(x => x["Today"].ToString())
            //                  .FirstOrDefault();

            return model;
        }

        public ScheduledVisitViewModel TechSchedules()
        {
            var model = new ScheduledVisitViewModel();
            model.TechSchedules = sql.GetData(query.GetSchedule(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.TechSchedule
            {
                StoreCode = x["U_StoreCode"].ToString(),
                Description = x["Description"].ToString(),
                SchedType = x["SchedType"].ToString(),
                ForeignName = x["ForeignName"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                Tenant = x["Tenant"].ToString(),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                Serial = x["Serial"].ToString(),
                Technician = x["Technician"].ToString(),
                Status = "Pending",
            }).ToList();
            return model;
        }

        public ScheduledVisitViewModel GetAllSites()
        {
            var model = new ScheduledVisitViewModel();
            model.AllListOfSites = sql.GetData(query.GetAllSites(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.ListOfSites
            {
                Branch = x["Branch"].ToString(),
                Transacted = x["Transacted"].ToString(),
                NoOfTenants = x["TotalNoOfTenants"].ToString(),
                Consumptions = x["Consumption"].ToString() + " " + "KG",
            }).ToList();
            return model;
        }


        public ScheduledVisitViewModel GetCriticalTankss()
        {
            var model = new ScheduledVisitViewModel();
            model.CriticalTanks = GetCriticalTanks();
            return model;
        }


        public string GetTransacted(string branch)
        {
            string query = $@"SELECT COUNT(c.U_CustomerGroup) as Transacted, REPLACE(C.U_CustomerGroup,'''','') as CustomerGroup FROM  ORDR AS B 
                    inner join RDR1 as C on B.DocEntry = C.DocEntry WHERE B.U_Remarks LIKE '%ICAP%' and REPLACE(C.U_CustomerGroup,'''','') = '{branch}'
                    GROUP BY c.U_CustomerGroup,  C.U_CustomerGroup";
            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
            string transact = "";
            if (row != null)
            {
                transact = row["Transacted"].ToString();
            }
            return transact;
        }

        public int GetConsumption(string branch)
        {
            string query = $@"SELECT ISNULL(SUM(C.U_Consumption),0) as Consumption FROM  ORDR AS B 
                    inner join RDR1 as C on B.DocEntry = C.DocEntry WHERE B.U_Remarks LIKE '%ICAP%' and REPLACE(C.U_CustomerGroup,'''','') = '{branch}'";
            var row = sql.GetData(query, sql.GetConnection("SAP")).AsEnumerable().FirstOrDefault();
            int consumption = 0;
            if (row != null)
            {
                consumption = Convert.ToInt32(row["Consumption"]);
            }
            return consumption;
        }


        public ScheduledVisitViewModel GetReference(string id)
        {
            var model = new ScheduledVisitViewModel();
            //model.ImgAcknowledgement = db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Acknowledgement").Select(z => z.Title).FirstOrDefault() == null ? "" : db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Acknowledgement").Select(z => z.Title).FirstOrDefault().Replace("~", "");
            //model.ImgPressure = db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Pressure").Select(z => z.Title).FirstOrDefault() == null ? "" : db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Pressure").Select(z => z.Title).FirstOrDefault().Replace("~", "");
            //model.ImgTemperature = db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Temperature").Select(z => z.Title).FirstOrDefault() == null ? "" : db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Temperature").Select(z => z.Title).FirstOrDefault().Replace("~", "");
            //model.ImgMeter = db.Settings.Where(x => x.ClusterCode == "CONNECTION_SETTINGS" && x.Title == "GasMeter").Select(z => z.Title).FirstOrDefault() == null ? "" : db.Settings.Where(x => x.ClusterCode == "PATH_SETTINGS" && x.Title == "Path_Meter").Select(z => z.Value).FirstOrDefault().Replace("~", "");

            var img = sql.GetData(query.GetImageFIleName(id), sql.GetConnection("ICapWeb")).AsEnumerable() is null ? " " : sql.GetData(query.GetImageFIleName(id), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => x["img"].ToString()).FirstOrDefault();
            model.ImgMeter = String.IsNullOrEmpty(img) ? " " : img.Replace("~", "");

            return model;
        }

        public List<ScheduledVisitViewModel.CriticalTanksViewModel> GetCriticalTanks()
        {
            //var gastanks = db.GasTanks.AsEnumerable().Where(x => x.Serial != null)
            //                 //.ToList()
            //                 //.GroupBy(x => x.Serial)
            //                 //.Select(x => x.OrderByDescending(y => y.ReadDate)
            //                 //              .FirstOrDefault())
            //                 //.ToList()
            //                 .Select(x => new ScheduledVisitViewModel.CriticalTanksViewModel
            //                 {
            //                     Serial = x.Serial.ToString(),
            //                     ReadDate = DateTime.Now.ToString(), /*x.ReadDate.ToString("MM/dd/yyyy h:mm tt"),*/
            //                     Reading = Convert.ToDouble(x.Reading),
            //                     IsCritical = false
            //                 })
            //                 .ToList();
            string squery = $@"SELECT [Serial],[ReadDate],[Reading]  FROM [GasTankModels] Where ISNULL(Serial,'') <> '' group by [Serial], [ReadDate], [Reading] order by ReadDate desc";
            var gastanks = sql.GetData(squery, sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new ScheduledVisitViewModel.CriticalTanksViewModel
                            {
                                Serial = x["Serial"].ToString(),
                                ReadDate = DateTime.Now.ToString(), /*x.ReadDate.ToString("MM/dd/yyyy h:mm tt"),*/
                                Reading = Convert.ToDouble(x["Reading"]),
                                IsCritical = false
                            }).ToList();
            if (gastanks == null)
            {
                gastanks = new List<ScheduledVisitViewModel.CriticalTanksViewModel>();
            }
            else
            {
                foreach (var gastank in gastanks)
                {
                    // var serial = sql.GetData(query.GetSerialByWarehouse(gastank.Serial), sql.GetConnection("SAP"))?                    
                    var serial = sql.GetData(query.GetSerialStoreCode(gastank.Serial), sql.GetConnection("SAP"))?
                                   .AsEnumerable()?
                                   .Select(x => new
                                   {
                                       StoreCode = x["IntrSerial"].ToString(),
                                       Store = x["WhsName"].ToString()
                                   })
                                   .FirstOrDefault();
                    if (serial != null)
                    {
                        gastank.CardName = serial.Store;
                        gastank.CardCode = serial.StoreCode;
                    }

                    #region UNUSED_PER_CHECKING_DENSO
                    //var tankMaintenance = db.TankLevelMaintenance
                    //                        .Where(x => x.CardCode == gastank.CardCode)
                    //                        .ToList()
                    //                        .FirstOrDefault();

                    //if (tankMaintenance != null)
                    //{
                    //    gastank.MinPressure = Convert.ToInt32(tankMaintenance.Minimum);
                    //    gastank.MaxPressure = Convert.ToInt32(tankMaintenance.Maximum);

                    //}
                    //else
                    //{

                    //    var minmax = db.TankLevelMaintenance.ToList().FirstOrDefault();
                    //    gastank.MinPressure = Convert.ToInt32(minmax.Minimum);
                    //    gastank.MaxPressure = Convert.ToInt32(minmax.Maximum);
                    //}
                    #endregion

                    gastank.IsCritical = (gastank.Reading <= gastank.MinPressure) && (gastank.Reading >= gastank.MaxPressure);

                }
            }
            return gastanks;
        }


        public ScheduledVisitViewModel GetSchedules(string SchedType, string Status)
        {
            var model = new ScheduledVisitViewModel();
            model.TechSchedules = sql.GetData(query.GetSchedule(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.TechSchedule
            {
                StoreCode = x["U_StoreCode"].ToString(),
                Description = x["Description"].ToString(),
                SchedType = x["SchedType"].ToString(),
                ForeignName = x["ForeignName"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                Tenant = x["Tenant"].ToString(),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                Serial = x["Serial"].ToString(),
                Technician = x["Technician"].ToString(),
                SchedDate = DateTime.Now.Date.ToString("MM/dd/yyyy"),
                CreateDate = x["CreateDate"].ToString(),
                Status = "Pending",

            }).ToList();

            model.TechSchedules.AsEnumerable()
                  .Where(y => db.TransactionLogs.AsEnumerable().Where(x => x.CardCode == y.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any() && y.SchedType.ToLower().Contains("tank"))
                  .Select(x => { x.Status = "Done"; return x; });

            model.TechSchedules.AsEnumerable()
                 .Where(y => db.GasTanks.AsEnumerable().Where(x => x.Serial == y.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any() && y.SchedType.ToLower().Contains("meter"))
                 .Select(x => { x.Status = "Done"; return x; });

            model.TechSchedules = model.TechSchedules.AsEnumerable().Where(x => x.SchedType.ToLower().Contains(SchedType.ToLower()) && x.Status.ToLower().Contains(Status.ToLower())).ToList();
            return model;
        }

        public ScheduledVisitViewModel ResetSchedules()
        {
            var model = new ScheduledVisitViewModel();
            model.TechSchedules = sql.GetData(query.GetSchedule(), sql.GetConnection("SAP")).AsEnumerable().Select(x => new ScheduledVisitViewModel.TechSchedule
            {
                StoreCode = x["U_StoreCode"].ToString(),
                Description = x["Description"].ToString(),
                SchedType = x["SchedType"].ToString(),
                ForeignName = x["ForeignName"].ToString(),
                CustomerGroup = x["CustomerGroup"].ToString(),
                Tenant = x["Tenant"].ToString(),
                ItemCode = x["ItemCode"].ToString(),
                ItemName = x["ItemName"].ToString(),
                Serial = x["Serial"].ToString(),
                Technician = x["Technician"].ToString(),
                SchedDate = DateTime.Now.Date.ToString("MM/dd/yyyy"),
                CreateDate = x["CreateDate"].ToString(),
                Status = "Pending",

            }).ToList();

            model.TechSchedules.AsEnumerable()
                  .Where(y => db.TransactionLogs.AsEnumerable().Where(x => x.CardCode == y.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any() && y.SchedType.ToLower().Contains("tank"))
                  .Select(x => { x.Status = "Done"; return x; });

            model.TechSchedules.AsEnumerable()
                 .Where(y => db.GasTanks.AsEnumerable().Where(x => x.Serial == y.Serial && Convert.ToDateTime(x.ReadDate).Date == DateTime.Now.Date).Any() && y.SchedType.ToLower().Contains("meter"))
                 .Select(x => { x.Status = "Done"; return x; });
            return model;
        }

    }
}