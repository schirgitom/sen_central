using DAL.UnitOfWork;
using Newtonsoft.Json;
using System.ComponentModel;

namespace Utils.Consul
{
    public class ConsulSettingsHandler : ISettingsHandler
    {
        ISettings Settings { get; set; }
        public ConsulSettingsHandler(ISettings settings)
        {
            Settings = settings;
        }
        public async Task Load()
        {
            using (ConsulClient cli = new ConsulClient())
            {
                Boolean conn = await cli.Connect();

                if (conn)
                {
                    try
                    {
                        String logger = await cli.GetKey("Central/Logger");
                        Settings.LoggerSettings = logger;
                        String mongodb = await cli.GetKey("Central/Database");

                        DBSettings dbSettings = JsonConvert.DeserializeObject<DBSettings>(mongodb);
                        Settings.DbSettings = dbSettings;
                    }
                    catch (Exception ex)
                    {
                        WarningException myEx = new WarningException("Error during reading configuration", ex);
                        Console.WriteLine(myEx);
                    }

                }

            }
        }
    }
}
