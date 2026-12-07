using BankSphere.Exceptions;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Util
{
    public static class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            try
            {
                string connStr = PropertyUtil.GetConnectionString();
                SqlConnection conn = new SqlConnection(connStr);
                conn.Open();
                return conn;
            }
            catch (Exception ex)
            {
                throw new DatabaseConnectionException("Failed to connect to BankSphereDB: " + ex.Message);
            }
        }
    }
}
