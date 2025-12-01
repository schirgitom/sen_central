using DBContext.Model;

namespace DBContext.Repository.Impl;

public class AirInsideDeviceRepository : EntityRepository<AirInsideDevice>, IAirInsideDeviceRepository
{
    public AirInsideDeviceRepository(DBContext context) : base(context)
    {

    }

    
    public async Task<AirInsideDevice> CreateAsync(AirInsideDevice entity)
    {
        AirInsideDevice cust = await FindByDeviceIDAsync(entity.DeviceID);

        if (cust == null)
        {
            return await base.CreateAsync(entity);
        }

        return cust;
    }

    public Task<AirInsideDevice> FindByDeviceIDAsync(string deviceid)
    {
        return Find(x => x.DeviceID.ToLower().Equals(deviceid.ToLower()));
    }

 
}