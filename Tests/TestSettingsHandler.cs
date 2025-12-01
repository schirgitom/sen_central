using DAL.UnitOfWork;
using Utils;

namespace Tests
{
    public class TestSettingsHandler : ISettingsHandler
    {
        ISettings Settings = null;
        public TestSettingsHandler(ISettings settings)
        {
            this.Settings = settings;
        }

        public async Task Load()
        {
           // Settings.LoggerSettings = "{\"Using\": [ \"Serilog.Sinks.Console\", \"Serilog.Sinks.File\", \"Serilog.Enrichers.Environment\" ],\r\n    \"MinimumLevel\": {\r\n      \"Default\": \"Verbose\",\r\n      \"Override\": {\r\n        \"Microsoft\": \"Warning\",\r\n        \"System\": \"Warning\",\r\n        \"Context.DataAcquisition\": \"Warning\"\r\n      }\r\n    },\r\n    \"WriteTo\": [\r\n      {\r\n        \"Name\": \"Console\",\r\n        \"Args\": {\r\n          \"theme\": \"Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme::Code, Serilog.Sinks.Console\",\r\n          \"outputTemplate\": \"{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}\"\r\n        }\r\n      },\r\n      {\r\n        \"Name\": \"File\",\r\n        \"Args\": {\r\n          \"path\": \"\\\\Logs\\\\log.log\",\r\n          \"rollingInterval\": \"Day\"\r\n        }\r\n      }\r\n    ],\r\n    \"Enrich\": [ \"FromLogContext\", \"WithMachineName\", \"WithThreadId\" ]}";

           String cfg = "{\n  \"Serilog\": {\n    \"MinimumLevel\": {\n      \"Default\": \"Information\",\n      \"Override\": {\n        \"Microsoft\": \"Warning\",\n        \"System\": \"Warning\"\n      }\n    },\n    \"WriteTo\": [\n      {\n        \"Name\": \"Console\"\n      },\n      {\n        \"Name\": \"File\",\n        \"Args\": {\n          \"path\": \"Logs/log-.txt\",\n          \"rollingInterval\": \"Day\"\n        }\n      }\n    ],\n    \"Enrich\": [\"FromLogContext\", \"WithMachineName\"]\n  }\n}\n";
           Settings.LoggerSettings = cfg;
           
           
         /*   DBSettings db = new DBSettings();
            db.Host = "127.0.0.1";
            db.Database = "central";
            db.Username = "root";
            db.Password = "root";
            db.Port = 5433;*/

            
            DBSettings db = new DBSettings();
            db.Host = "65.21.149.4";
            db.Database = "Central";
            db.Username = "postgres";
            db.Password = "Energiewerk2025!";
            db.Port = 5432;
            Settings.DbSettings = db;

        }
    }
}