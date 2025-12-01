using DBContext.Repository.Impl;
using Services;

namespace CentralAPI;

public interface IGlobalService
{
    
    public IEnergyDeviceService EnergyDeviceService { get; }
    
    public IAirInsideDeviceService AirInsideDeviceService { get; }
    public IAirOutsideDeviceService AirOutsideDeviceService { get; }
    
}

