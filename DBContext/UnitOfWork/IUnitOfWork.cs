using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using Model;

namespace DBContext.UnitOfWork
{
    public interface IUnitOfWork
    {
        DBContext Context { get; }


        IEnergyDeviceRepository EnergyDevices { get; }
        
        IAirInsideDeviceRepository AirInsideDevices { get; }
        
        IAirOutsideDeviceRepository AirOutsideDevices { get; }

        Task<int> SaveChangesAsync();


    }
}
