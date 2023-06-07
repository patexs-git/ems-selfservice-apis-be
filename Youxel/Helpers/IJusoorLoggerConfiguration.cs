using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using System.Data;
using System.Collections.ObjectModel;
using Serilog.Context;

namespace Youxel.Helpers
{
    public static class IJusoorLoggerConfiguration
    {
        public static Serilog.LoggerConfiguration CreateLoggerConfiguration(string applicationName)
        {
            var loggerConfiguration = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Error)
                .MinimumLevel.Override("System", LogEventLevel.Error)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("ApplicationName", applicationName);
            return loggerConfiguration;
        }

        public static LoggerConfiguration WriteToSql(this Serilog.LoggerConfiguration loggerConfiguration, string connectionString)
        {
            var columnOptions = new ColumnOptions
            {
                AdditionalColumns = new Collection<SqlColumn>
                {
                    new SqlColumn { ColumnName = "ApplicationName", DataType = SqlDbType.NVarChar, DataLength = 64, AllowNull = true },
                    new SqlColumn { ColumnName = "stc-request-id", DataType = SqlDbType.NVarChar, DataLength = 64, AllowNull = true },
                    new SqlColumn { ColumnName = "UserEmail", DataType = SqlDbType.NVarChar, DataLength = 64, AllowNull = true }


                }
            };
            loggerConfiguration.WriteTo.MSSqlServer(connectionString, "Logs", autoCreateSqlTable: true, columnOptions: columnOptions);
            return loggerConfiguration;
        }

    }
}
