using System.Configuration;
using System;

namespace DVLD_DataAccess
{
    public class clsDataAccessSettings
    {
        public static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["DVLD"].ConnectionString;
    }
}