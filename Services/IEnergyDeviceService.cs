using DBContext.Model;

namespace Services;

public interface IEnergyDeviceService : IService<EnergyDevice>
{
    public Task<EnergyDevice> FindByDeviceIDAsync(string deviceid);
    
}