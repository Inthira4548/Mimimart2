using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Mimimart2
{
    internal class ConnectDB
    {
        public static SqlConnection ConnecMinimart()
        {
            string ServerName = @"LAPTOP-RHK0T6V6\SQLExpress";
            string databaseName = "Minimart";

            string ConnectionString =
                $"Data Source={ServerName};Initial Catalog={databaseName};Integrated Security=True;TrustServerCertificate=True;";

            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }

   
}
