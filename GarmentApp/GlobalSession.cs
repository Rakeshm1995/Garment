using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarmentApp
{
    //internal class GlobalSession
    //{
    //}

    public static class GlobalSession
    {
        public static int FinancialYearId { get; set; }

        public static string YearName { get; set; }

        // Optional: store user info also
        public static int UserId { get; set; }
        public static string UserName { get; set; }
    }
}
