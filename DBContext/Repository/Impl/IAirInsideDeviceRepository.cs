using DBContext.Model;

namespace DBContext.Repository.Impl;

public interface IAirInsideDeviceRepository: IEntityRepository<AirInsideDevice>
{
    Task<AirInsideDevice> FindByDeviceIDAsync(string deviceid);
}
