using System;
using System.Configuration;

namespace EmployeeService.Data
{
    internal static class DbConnectionString
    {
        private const string EnvKey = "EmployeeDb_ConnectionString";
        private const string ConfigKey = "EmployeeDb";

        public static string Get()
        {
            var fromEnv = Environment.GetEnvironmentVariable(EnvKey);
            var fromConfig = ConfigurationManager.ConnectionStrings[ConfigKey]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(fromEnv) && string.IsNullOrWhiteSpace(fromConfig))
                throw new InvalidOperationException("EmployeeDb connection string not configured. Set EmployeeDb_ConnectionString environment variable or EmployeeDb in connectionStrings.");
            return fromEnv ?? fromConfig;
        }
    }
}
