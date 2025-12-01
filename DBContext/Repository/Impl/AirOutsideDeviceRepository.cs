using DBContext.Model;

namespace DBContext.Repository.Impl;

public class AirOutsideDeviceRepository : EntityRepository<AirOutsideDevice>, IAirOutsideDeviceRepository
{
    public AirOutsideDeviceRepository(DBContext context) : base(context)
    {

    }

    
    public async Task<AirOutsideDevice> CreateAsync(AirOutsideDevice entity)
    {
        AirOutsideDevice cust = await FindByDeviceIDAsync(entity.DeviceID);

        if (cust == null)
        {
            return await base.CreateAsync(entity);
        }

        return cust;
    }

    public Task<AirOutsideDevice> FindByDeviceIDAsync(string deviceid)
    {
        return Find(x => x.DeviceID.ToLower().Equals(deviceid.ToLower()));
    }

 
}