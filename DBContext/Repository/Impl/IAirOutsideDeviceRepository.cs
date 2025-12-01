using DBContext.Model;

namespace DBContext.Repository.Impl;

public interface IAirOutsideDeviceRepository: IEntityRepository<AirOutsideDevice>
{
    Task<AirOutsideDevice> FindByDeviceIDAsync(string deviceid);
}
