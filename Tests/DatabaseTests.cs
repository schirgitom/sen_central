using DBContext.Model;
using DBContext.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework.Constraints;
using Serilog;
using Utilities.Logging;
using Utils;

namespace Tests;

public class DatabaseTests
{
    
    protected ISettings Settings;
    protected ISettingsHandler SettingsHandler;
    protected IUnitOfWork UnitOfWork;
    private CentralLogger CentralLogger;
    [SetUp]
    public async Task Setup()
    {


        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<ISettings, CentralSettings>();
        serviceCollection.AddSingleton<ISettingsHandler, TestSettingsHandler>();
        // serviceCollection.AddSingleton<IAquariumLogger, AquariumLogger>();

        serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();

        var serviceProvider = serviceCollection.BuildServiceProvider();


        Settings = serviceProvider.GetRequiredService<ISettings>();
        SettingsHandler = serviceProvider.GetRequiredService<ISettingsHandler>();
        await SettingsHandler.Load();
        CentralLogger = new CentralLogger(Settings);
        await CentralLogger.Init();

        UnitOfWork = serviceProvider.GetRequiredService<IUnitOfWork>();

        ILogger log = CentralLogger.Logger;
            
        log.Information("Starting test");
    }

    [Test]
    public async Task TestGetDevices()
    {
        List<EnergyDevice> devices = await UnitOfWork.EnergyDevices.Get(x =>true);
        
        Assert.IsNotNull(devices);
    }
    
    
  

    [Test]
    public async Task CreateDeviceForSharky()
    {

        await CreateDevicesForTest("70B3D5E75E023DD5QoS", "Schirgi");
        /*    await CreateDevicesForTest("Temp", "94193A0104002F5D", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006D4C", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006CC1", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C19", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C18", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C15", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C14", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C13", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C0E", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C0B", "Sharky", "Temp");
            await CreateDevicesForTest("Temp", "94193A0103006C09", "Sharky", "Temp");*/

    }

   

  

 

    private async Task CreateDevicesForTest(System.String devui,  String customername)
    {

        EnergyDevice device = await UnitOfWork.EnergyDevices.FindByDeviceIDAsync(devui);

       
        
        if (device == null)
        {
            device = new EnergyDevice();
            device.DeviceID = devui;
            device.Topic = "dataUp/" + devui;


            String cuno = customername.Replace(" ", "_");
            
            device.DeviceName = cuno+"-"+devui;
            device.DatabaseName = cuno+"_"+devui;
            device.Active = true;
            

            await UnitOfWork.EnergyDevices.CreateAsync(device);
            

            await UnitOfWork.SaveChangesAsync();
        }
        
      


    }
    
}