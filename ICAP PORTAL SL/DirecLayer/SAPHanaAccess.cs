using Sap.Data.Hana;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirecLayer
{
    public class SAPHanaAccess
    {
        public string GetConnection(string sAppName)
        {
            var output = ConfigurationManager.ConnectionStrings[sAppName] != null ? ConfigurationManager.ConnectionStrings[sAppName].ToString() : "";
            return output;
        }



        public DataTable GetData(string sQuery, string Connectionstring)
        {
            try
            {
                using (DataTable dt = new DataTable())
                {
                    {
                        using (var dataAdapter = new HanaDataAdapter(sQuery, Connectionstring))
                        {
                            using (var dataTable = new DataTable())
                            {
                                dataAdapter.Fill(dataTable);
                                return dataTable;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            { return null; }

            //return output;
        }

        public DataSet GetDataDS(string query, string Connectionstring)
        {
            DataSet ret = null;
            try
            {
                using (HanaDataAdapter da = new HanaDataAdapter(query, Connectionstring))
                {
                    using (DataSet ds = new DataSet())
                    {
                        da.Fill(ds);
                        ret = ds;
                    }
                }
            }
            catch (Exception ex) { ret = null; }
            return ret;
        }



        public bool Execute(string sQuery, string Connectionstring)
        {
            Boolean _bool = false;
            try
            {
                using (DataTable dt = new DataTable())
                {
                    using (HanaConnection con = new HanaConnection(Connectionstring))
                    {
                        HanaCommand cmd = new HanaCommand();
                        cmd = con.CreateCommand();
                        con.Open();
                        cmd.CommandText = sQuery;
                        cmd.ExecuteNonQuery();
                        _bool = true;
                    }
                }
            }
            catch (Exception ex)
            {
                //frmMain.NotiMsg(ex.Message, Color.Red);
            }
            return _bool;
        }

        public string ExecuteStr(string sQuery, string Connectionstring)
        {
            string ret = "";
            try
            {
                using (DataTable dt = new DataTable())
                {
                    using (HanaConnection con = new HanaConnection(Connectionstring))
                    {
                        HanaCommand cmd = new HanaCommand();
                        cmd = con.CreateCommand();
                        con.Open();
                        cmd.CommandText = sQuery;
                        cmd.ExecuteNonQuery();
                        ret = "Operation completed successfully.";
                    }
                }
            }
            catch (Exception ex)
            {
                ret = $"{ex.Message}";//frmMain.NotiMsg(ex.Message, Color.Red);
            }
            return ret;
        }

    }
}
