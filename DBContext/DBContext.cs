using DAL.UnitOfWork;
using DBContext.Model;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Utilities.Logging;
using Utils;

namespace DBContext;

public class DBContext: DbContext
{
    private ILogger log = CentralLogger.Logger.ForContext<DBContext>();

    private DBSettings Settings = null;


    public DBContext(ISettings settings) : base()
    {
        this.Settings = settings.DbSettings;
       
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (log != null)
        {
            log.Debug("Creating Connection String for Database {Database} on Host {Host} and Port {Port}",  Settings.Database, Settings.Host, Settings.Port);
        }

        System.String con = BuildConnectionString();

        optionsBuilder.UseNpgsql(con).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }
    
    
    public DbSet<Device> Devices { get; set; }
    public DbSet<EnergyDevice> EnergyDevices { get; set; }
    public DbSet<AirInsideDevice> AirInsideDevices { get; set; }
    public DbSet<AirOutsideDevice> AirOutsideDeviceDevices { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Konfiguration der Vererbung (Table-Per-Hierarchy)
        modelBuilder.Entity<Device>()
            .HasDiscriminator(b => b.DeviceType)
            .HasValue<EnergyDevice>("EnergyDevice");
        
        modelBuilder.Entity<Device>()
            .HasDiscriminator(b => b.DeviceType)
            .HasValue<AirInsideDevice>("AirInsideDevice");
        
        modelBuilder.Entity<Device>()
            .HasDiscriminator(b => b.DeviceType)
            .HasValue<AirOutsideDevice>("AirOutsideDevice");
    }

    public async Task EnsureDatabaseCreatedAsync()
    {
        if (log != null)
        {
            log.Debug("Ensuring that model is created");
        }

        try
        {
            this.Database.Migrate();
            this.Database.EnsureCreated();
        }
        catch (Exception ex)
        {
            if (log != null)
            {
                log.Fatal(ex, "Could not create Database ");
            }
            else
            {
                Console.Error.WriteLine(ex.ToString());
            }
        }
    }
    
    private string BuildConnectionString()
    {
        var cs = $"Host={Settings.Host};Port={Settings.Port};Database={Settings.Database};Username={Settings.Username};Password={Settings.Password};Ssl Mode={Settings.SslMode};Pooling={Settings.Pooling}";
        if (Settings.Pooling)
        {
            cs += $";MinPoolSize={Settings.MinPoolSize};MaxPoolSize={Settings.MaxPoolSize}";
        }
        cs += $";Timeout={Settings.ConnectionTimeout};Command Timeout={Settings.CommandTimeout}";
        
        return cs;
    }

}