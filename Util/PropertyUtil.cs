using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankSphere.Util
{
    public static class PropertyUtil
    {
        public static string GetConnectionString()
        {
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            string? connStr = config.GetConnectionString("BankSphereDB");
            if (string.IsNullOrEmpty(connStr))
            {
                throw new Exception("Connection string 'BankSphereDB' not found in appsettings.json.");
            }
            return connStr;
        }
    }
}
