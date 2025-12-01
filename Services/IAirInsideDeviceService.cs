using DBContext.Model;

namespace Services;

public interface IAirInsideDeviceService : IService<AirInsideDevice>
{
    public Task<AirInsideDevice> FindByDeviceIDAsync(string deviceid);
    
}