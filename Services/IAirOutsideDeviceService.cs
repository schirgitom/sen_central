using DBContext.Model;

namespace Services;

public interface IAirOutsideDeviceService : IService<AirOutsideDevice>
{
    public Task<AirOutsideDevice> FindByDeviceIDAsync(string deviceid);
    
}