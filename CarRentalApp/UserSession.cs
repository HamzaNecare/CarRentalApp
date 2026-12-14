using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarRentalApp.Models;

namespace CarRentalApp
{
    public static class UserSession
    {
        public static string Username { get; set; }

        public static void Clear()
        {
            Username = null;
        }

        public static User CurrentUser { get; set; }

    }
}
