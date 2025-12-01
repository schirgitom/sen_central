using DBContext.Model;

namespace DBContext.Repository.Impl;

public class EnergyDeviceRepository : EntityRepository<EnergyDevice>, IEnergyDeviceRepository
{
    public EnergyDeviceRepository(DBContext context) : base(context)
    {

    }

    
    public async Task<EnergyDevice> CreateAsync(EnergyDevice entity)
    {
        EnergyDevice cust = await FindByDeviceIDAsync(entity.DeviceID);

        if (cust == null)
        {
            return await base.CreateAsync(entity);
        }

        return cust;
    }

    public Task<EnergyDevice> FindByDeviceIDAsync(string deviceid)
    {
        return Find(x => x.DeviceID.ToLower().Equals(deviceid.ToLower()));
    }

 
}