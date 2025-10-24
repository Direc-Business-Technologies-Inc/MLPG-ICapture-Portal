using DirecLayer;
using DomainLayer.Models;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;

namespace iCapPortal.Services
{
    public class ConfigurationService : IConfigurationRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public string SaveSettings(ConfigurationViewModel.ConnectionSetting model)
        {
            var result = string.Empty;
            try
            {
                Setting SLSet = new Setting();
                foreach (var set in model.Sets.ToList())
                {
                    var res = db.Settings.ToList().Find(x => x.Title == set.Name);
                    if (res != null)
                    {
                        res.Value = set.Value;
                        res.IsActive = true;
                        res.UpdateDate = DateTime.Now;
                        db.SaveChanges();
                    }
                    else
                    {
                        SLSet.ClusterCode = model.Cluster;
                        SLSet.Title = set.Name;
                        SLSet.Value = set.Value;
                        SLSet.CreateDate = DateTime.Now;
                        db.Settings.Add(SLSet);
                        db.SaveChanges();
                    }
                }

                return result;
            }

            catch (Exception ex)
            {
                return $"Error {ex}";
            }
        }

        public ConfigurationViewModel GetSetting()
        {
            ConfigurationViewModel model = new ConfigurationViewModel();
            
            model.SettingsList = db.Settings.
             Select(x => new ConfigurationViewModel.Settings
             {
                 ClusterCode = x.ClusterCode,
                 Title = x.Title,
                 Desc = x.Value,
                 UpdateDate = x.UpdateDate.HasValue ? x.UpdateDate : x.CreateDate,
                 IsActive = x.IsActive,
             }).ToList();
            
                model.ConnectionSettingsList = model.SettingsList.Where(x => x.ClusterCode == "SL_SETTINGS").ToList();
                model.PathSettingsList = model.SettingsList.Where(x => x.ClusterCode == "CONNECTION_SETTINGS").ToList();
                model.PostSettingsList = model.SettingsList.Where(x => x.ClusterCode == "POSTING_SETTINGS").ToList();

            return model;
        }
        //public ConfigurationViewModel GetSettings()
        //{
        //    //sa kung sino man mag mamana neto sorrna tinamad ako i type paulit ulit yung variable name saka getbyclustercode AHAHAH -sh

        //    ConfigurationViewModel viewModel = new ConfigurationViewModel();

        //    Type viewmodelType = viewModel.GetType();
        //    IList<PropertyInfo> props = new List<PropertyInfo>(viewmodelType.GetProperties()); // getting all objects inside of viewmodelType ex. pathsetting,connectionsetting,automaticposting

        //    foreach (PropertyInfo prop in props)
        //    {
        //        object propValue = prop.GetValue(viewModel, null); // finding prop inside viewmodel then getting the value from viewmodel
        //        // ex. inside pathsetting object > apiurl, tanklevelpath, gasmeterpath etc/
        //        Type propType = propValue.GetType();

        //        var models = GetByClusterCode(propType.Name); // get existing settings by cluster code ex. pathsetting,connectionsetting,automaticposting

        //        IList<PropertyInfo> innerProps = new List<PropertyInfo>(propType.GetProperties());//getting all objects inside of propvalue
        //        foreach (var innerProp in innerProps)
        //        {
        //            if (models.Any(x => x.Name == innerProp.Name)) // check if fields exists in database
        //            {
        //                //set object's value to database result's value (with datatype conversion)
        //                innerProp.SetValue(propValue, Convert.ChangeType(models.Where(x => x.Name == innerProp.Name).FirstOrDefault().Value, innerProp.PropertyType));
        //            }
        //        }

        //    }

        //    return viewModel;
        //}

        //public List<SettingsModel> GetByClusterCode(string clusterCode)
        //{
        //    var models = db.Settings.Where(x => x.ClusterCode == clusterCode).ToList();
        //    return models;
        //}
        //public List<SapCompanies> GetCompanies(ConfigurationViewModel viewModel)
        //{
        //    var connectionString = new StringBuilder();
        //    connectionString.Append($"Data Source={viewModel.ConnectionSetting.Server};");
        //    connectionString.Append("Persist Security Info=True;");
        //    connectionString.Append($"User ID={viewModel.ConnectionSetting.UserId};");
        //    connectionString.Append($"Password={viewModel.ConnectionSetting.Password};");
        //    connectionString.Append($"Initial Catalog= SBO-COMMON;");
        //    connectionString.Append("Connection Timeout=0;"); //set connection to sbo common


        //    var companies = MsSqlAccess.Get(
        //                 connectionString.ToString(),
        //                 QueryHelper.GetCompanies())
        //            .AsEnumerable().Select(x => new SapCompanies
        //            {
        //                Company = x["cmpName"].ToString(),
        //                Database = x["dbName"].ToString(),
        //                Localization = x["LOC"].ToString(),
        //                Version = x["versStr"].ToString(),

        //            }).ToList();

        //    return companies;
        //}

        //public void SaveConfig(ConfigurationViewModel viewModel)
        //{

        //    //viewmodel - nested objects
        //    Type viewmodelType = viewModel.GetType();
        //    IList<PropertyInfo> props = new List<PropertyInfo>(viewmodelType.GetProperties()); // getting all objects inside of viewmodelType

        //    foreach (PropertyInfo prop in props)
        //    {
        //        object propValue = prop.GetValue(viewModel, null); // finding prop inside viewmodel then getting the value from viewmodel
        //        Type propType = propValue.GetType(); 

        //        IList<PropertyInfo> innerProps = new List<PropertyInfo>(propType.GetProperties());//getting all objects inside of propvalue
        //        foreach (var innerProp in innerProps)
        //        {
        //            object innerPropValue = innerProp.GetValue(propValue, null); //finding innerprop inside propvalue then getting the value from provalue

        //            if (innerPropValue != null)
        //            {
        //                SaveToSettings(innerProp.Name,innerPropValue.ToString(),propType.Name);
        //            }
        //        }

        //    }
        //}


        //public void SaveToSettings(string fieldName, string value, string clusterCode)
        //{
        //    if (db.Settings.Any(x => x.Name == fieldName && x.ClusterCode == clusterCode))
        //    {
        //        var model = db.Settings.Where(x => x.Name == fieldName && x.ClusterCode == clusterCode).FirstOrDefault();
        //        model.Value = value;
        //        model.UpdateUserId = HttpContext.Current.User.Identity.GetUserId();
        //        model.UpdateDate = DateTime.Now;
        //        db.Entry(model).State = EntityState.Modified;
        //        db.SaveChanges();
        //    }
        //    else
        //    {
        //        SettingsModel model = new SettingsModel
        //        {
        //            ClusterCode = clusterCode,
        //            Name = fieldName,
        //            Value = value,
        //            CreateDate = DateTime.Now,
        //            CreateUserId = HttpContext.Current.User.Identity.GetUserId(),
        //            IsActive = true,
        //        };

        //        db.Settings.Add(model);
        //        db.SaveChanges();
        //    }
        //}
        public string settingsSetup()
        {
            var result = string.Empty;
            Setting setting = new Setting();



            return result;
        }
    }
}