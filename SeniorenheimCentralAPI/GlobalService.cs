using DBContext.UnitOfWork;
using Services;

namespace CentralAPI;

public class GlobalService : IGlobalService
{
    public IUnitOfWork UnitOfWork { get; set; }

    public GlobalService(IUnitOfWork unitOfWork)
    {
        this.UnitOfWork = unitOfWork;
    }


    
    public IEnergyDeviceService EnergyDeviceService => new EnergyDeviceService(UnitOfWork, UnitOfWork.EnergyDevices);
    public IAirInsideDeviceService AirInsideDeviceService => new AirInsideDeviceService(UnitOfWork, UnitOfWork.AirInsideDevices);
    public IAirOutsideDeviceService AirOutsideDeviceService => new AirOutsideDeviceService(UnitOfWork, UnitOfWork.AirOutsideDevices);
}