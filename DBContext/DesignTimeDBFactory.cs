using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Metadata;
using Utilities.Logging;
using Utils;
using Utils.Consul;

namespace DBContext;

    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DBContext>
    {
        public DBContext CreateDbContext(string[] args)
        {
            CentralSettings settings = new CentralSettings();


            ConsulSettingsHandler consul = new ConsulSettingsHandler(settings);
            Task load = consul.Load();
            load.Wait();

            CentralLogger logger = new CentralLogger(settings);
            Task tsk = logger.Init();
            tsk.Wait();
           

            DBContext context = new DBContext(settings);

            //var builder = new DbContextOptionsBuilder<TimeScaleContext>();
            //var connectionString = configuration.GetConnectionString("MyDbContext");

            //builder.UseNpgsql(con, b => b.CommandTimeout(120)).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            //  builder.UseSqlServer(connectionString);

            return context;
        }
    }