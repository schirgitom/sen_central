using DBContext.Model;

namespace DBContext.Repository.Impl;

public interface IEnergyDeviceRepository: IEntityRepository<EnergyDevice>
{
    Task<EnergyDevice> FindByDeviceIDAsync(string deviceid);
}
