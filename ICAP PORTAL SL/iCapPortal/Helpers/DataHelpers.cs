using iCapPortal.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace iCapPortal.Helpers
{
    public class DataHelpers
    {
        public string ConcatDecimal(string value)
        {
            ApplicationDbContext db = new ApplicationDbContext();
            if (value == "" || value == string.Empty || value == null)
            {
                return "0";
            }
            else if (value.Contains('.'))
            {
                var number = value.Split('.');
                var r = new Regex($@"^\d*[1-9]\d*$");
                if (r.IsMatch(number[1]))
                {
                    return string.Format(new NumberFormatInfo() { NumberDecimalDigits = Convert.ToInt32(db.Settings.Where(x => x.Title.ToLower().Contains("decimal")).Select(x => x.Value).FirstOrDefault()) },
                        "{0:F}", new decimal(Convert.ToDouble(value))).ToString();
                }
                else
                {
                    return number[0];
                }
            }
            else
            {
                return value;
            }


        }
    }
}