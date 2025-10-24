using MSXML2;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirecLayer
{
    public static class PostingHelpers

    {
        public static ServerXMLHTTP60 ServiceLayer = new ServerXMLHTTP60();
        public static MsSqlAccess sql = new MsSqlAccess();
        public static QueryHelper query = new QueryHelper();
        public static AppConfig config = new AppConfig();
  

        public static bool LoginAction()
        {
            try
            {
                //var settings = sql.GetData(query.GetSLSettings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new
                //{
                //    SLURL = x["SLURL"].ToString(),
                //    SLPort = x["SLPort"].ToString(),
                //    SLServerName = x["SLServerName"].ToString(),
                //    SLServerIPAddress = x["SLServerIPAddress"].ToString(),
                //    SLSAPDatabase = x["SLSAPDatabase"].ToString(),
                //    SLSAPDBUserID = x["SLSAPDBUserID"].ToString(),
                //    SLSAPDBPassword = x["SLSAPDBPassword"].ToString(),
                //    SLSAPUserId = x["SLSAPUserId"].ToString(),
                //    SLSAPPassword = x["SLSAPPassword"].ToString()
                //}).FirstOrDefault();

                string err;
                bool result = true;
                var json = new StringBuilder();
                json.AppendLine("{");
                json.AppendLine($@" ""CompanyDB"" : ""{sql.AppSettings("SAPDatabase")}"",");
                json.AppendLine($@" ""UserName"" : ""{sql.AppSettings("SAPDBUserID")}"",");
                json.AppendLine($@" ""Password"" : ""{sql.AppSettings("SAPDBPassword")}""");
                json.AppendLine("}");
                string text = json.ToString();
                ServiceLayer.open("POST", $@"{ServiceURL()}Login");
                ServiceLayer.setOption(SERVERXMLHTTP_OPTION.SXH_OPTION_IGNORE_SERVER_SSL_CERT_ERROR_FLAGS, 13056);
                try
                {
                    ServiceLayer.send(json.ToString());
                }
                catch (Exception ex)
                {
                    err = ex.Message;
                    result = false;
                    return result;
                }

                string ret = GetJsonValue(ServiceLayer.responseText, "SessionId");

                if (string.IsNullOrEmpty(ret))
                {
                    err = GetJsonError(ServiceLayer.responseText);
                    result = false;
                }
                else
                {
                    result = ret.Contains("-");
                    err = ret;
                }

                return result;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public static string ServiceURL()
        {
            //var settings = sql.GetData(query.GetSLSettings(), sql.GetConnection("ICapWeb")).AsEnumerable().Select(x => new
            //{
            //    SLURL = x["SLURL"].ToString(),
            //    SLPort = x["SLPort"].ToString(),
            //    SLServerName = x["SLServerName"].ToString(),
            //    SLServerIPAddress = x["SLServerIPAddress"].ToString(),
            //    SLSAPDatabase = x["SLSAPDatabase"].ToString(),
            //    SLSAPDBUserID = x["SLSAPDBUserID"].ToString(),
            //    SLSAPDBPassword = x["SLSAPDBPassword"].ToString(),
            //    SLSAPUserId = x["SLSAPUserId"].ToString(),
            //    SLSAPPassword = x["SLSAPPassword"].ToString()
            //}).FirstOrDefault();

            //var url = $"{sql.AppSettings("SLURL")}://{sql.AppSettings("SLServer")}:{sql.AppSettings("SLPort")}/b1s/v1/";
            var url = $"{sql.AppSettings("ServiceLayer")}/b1s/v1/";
            const string httpStr = "http://";
            const string httpsStr = "https://";
            if (!url.StartsWith(httpStr, true, null) &&
                !url.StartsWith(httpsStr, true, null))
            {
                url = httpStr + url;
            }

            if (ServiceLayer == null)
            { ServiceLayer = new ServerXMLHTTP60(); }

            return url;
        }

        public static string GetJsonValue(string json, string value)
        {
            try
            {
                if (json != null)
                {
                    JObject err = JObject.Parse(json);
                    if (err.ToString().Contains("error"))
                    {
                        return $"error : {GetJsonError(err.ToString())}";
                    }
                    else
                    {
                        return (string)err[value];
                    }
                }
                else
                {
                    return "";
                }
            }
            catch
            {
                if (json.Contains("error"))
                {
                    string retJson = GetJsonString(json, "");
                    var sbJson = new StringBuilder();
                    sbJson.Append("{" + retJson + "}}}");
                    return GetJsonError(sbJson.ToString());
                }
                else { return "Operation completed successfully"; }
            }
        }


        public static string GetJsonError(string json)
        {
            JObject err = JObject.Parse(json);
            return (string)err["error"]["message"]["value"];
        }

        public static string GetJsonString(string ret, string tag)
        {
            var startTag = "{";
            int startIndex = ret.IndexOf(startTag) + startTag.Length;
            int endIndex = ret.IndexOf("}", startIndex);
            return ret.Substring(startIndex, endIndex - startIndex);
        }

        public static string SBOResponse(string sMethod, string sModule, string sJson, string sRetValue)
        {
            //var output = true;
            string output = "";
            string url = ServiceURL();
            ServiceLayer.open(sMethod, $"{url}{sModule}");
            ServiceLayer.setOption(SERVERXMLHTTP_OPTION.SXH_OPTION_IGNORE_SERVER_SSL_CERT_ERROR_FLAGS, 13056);
            ServiceLayer.setTimeouts(1000000, 1000000, 1000000, 1000000);
            if (sModule.Contains("Attachments2"))
            {
                ServiceLayer.setRequestHeader("Content-Type", "multipart/form-data");
            }
            if (sMethod == "PATCH")
            {
                ServiceLayer.setRequestHeader("B1S-ReplaceCollectionsOnPatch", "true");
            }
            try
            {
                ServiceLayer.send(sJson);

                var response = ServiceLayer.responseText;

                output = sMethod == "GET" ? response : GetJsonValue(response, sRetValue);
            }
            catch (Exception ex)
            {
                output = ex.Message;
            }
            return output;
        }
    }
}
