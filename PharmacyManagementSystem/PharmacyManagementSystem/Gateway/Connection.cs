using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PharmacyManagementSystem.Gateway
{
    public class Connection
    {
        private SqlConnection Con;
        
        private void GetConnection()  
        {
            string constr = ConfigurationManager.ConnectionStrings["PharmacyCon"].ToString();
            Con = new SqlConnection(constr);

        }
    }
}