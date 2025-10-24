using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace iCapPortal.Helpers
{
    public class DateHelpers
    {
        public static IEnumerable<DateTime> GetDateRange(DateTime startDate, DateTime endDate)
        {
            if (endDate < startDate)
                throw new ArgumentException("endDate must be greater than or equal to startDate");

            while (startDate.Date <= endDate.Date)
            {
                yield return startDate;
                startDate = startDate.AddMonths(1);
            }
        }

    }
}