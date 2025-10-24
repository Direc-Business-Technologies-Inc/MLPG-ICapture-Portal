using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ViewModels
{
    public class ConfigurationViewModel
    {
        public string ClusterCode { get; set; }

        public ConnectionSetting ConSettings { get; set; }
        public List<Settings> ConnectionSettingsList { get; set; }
        public List<Settings> PathSettingsList { get; set; }
        public List<Settings> PostSettingsList { get; set; }
        public List<Settings> SettingsList { get; set; }

        public List<SLSettings> SLSettingsList { get; set; }

        public class Settings
        {
            public string ClusterCode { get; set; }
            public string Title { get; set; }
            public string Desc { get; set; }
            public DateTime? UpdateDate { get; set; }
            public bool IsActive { get; set; }
        }

        public class ConnectionSetting
        {
            public string Cluster { get; set; }
            public List<Set> Sets { get; set; }
            public class Set
            {
                public string Name { get; set; }
                public string Value { get; set; }
            }
        }

        public class PathSetting
        {
            public string ApiUrl { get; set; }
            public string TankLevelPath { get; set; }
            public string GasMeterPath { get; set; }
            public string PressurePath { get; set; }
            public string TemperaturePath { get; set; }
            public string GasAcknowledgementPath { get; set; }
            public string TankAcknowledgementPath { get; set; }
        }

        public class AutomaticPosting
        {
            public bool IsGoodIssueOn { get; set; }
        }
        public class xxx
        {
            public string CONNECTION_SETTINGS { get; set; }
            public string SL_SETTINGS { get; set; }
        }
        public class SLSettings
        {
            //public string SL_SETTINGS { get; set; }
            //public string CONNECTION_SETTINGS { get; set; }
            //public SLSet SLSetting { get; set; }
            //public List<SLSet> SLSets { get; set; }
            //public List<ConSet> ConSets { get; set; }

            public string SLPort { get; set; }
            public string SLServerName { get; set; }
            public string SLServerIPAddress { get; set; }
            public string SLSAPDatabase { get; set; }
            public string SLSAPDBUserID { get; set; }
            public string SLSAPDBPassword { get; set; }
            public string SLSAPUserId { get; set; }
            public string SLSAPPassword { get; set; }

            //public class SLSet
            //{
            //    public string SLPort { get; set; }
            //    public string SLServerName { get; set; }
            //    public string SLServerIPAddress { get; set; }
            //    public string SLSAPDatabase { get; set; }
            //    public string SLSAPDBUserID { get; set; }
            //    public string SLSAPDBPassword { get; set; }
            //    public string SLSAPUserId { get; set; }
            //    public string SLSAPPassword { get; set; }
            //}

            //public class ConSet
            //{
            //    public string API_URL { get; set; }
            //}
        }

    }

    public class SapCompanies
    {
        public string Company { get; set; }
        public string Database { get; set; }
        public string Localization { get; set; }
        public string Version { get; set; }
    }


    public class SettingsMigrationViewModel
    {

        public string ClusterCode { get; set; }
        public List<ClusterPropertiesViewModel> ClusterProperties { get; set; }

    }
    public class ClusterPropertiesViewModel
    {
        //public string DisplayName { get; set; }
        public string Title { get; set; }
        public string Value { get; set; }
        //public string Description { get; set; }
        //public string FieldType { get; set; }
    }
}
