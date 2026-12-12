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
            string basePath = File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json"))
                ? Directory.GetCurrentDirectory()
                : AppContext.BaseDirectory;

            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(basePath)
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
