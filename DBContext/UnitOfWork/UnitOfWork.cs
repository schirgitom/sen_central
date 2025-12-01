

using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using Serilog;
using Utilities.Logging;
using Utils;

namespace DBContext.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private ILogger Logger = CentralLogger.Logger;
        
        public DBContext Context { get; private set; } = null;
        public UnitOfWork(ISettings settings)
        {
            Context = new DBContext(settings);
        }

        public IEnergyDeviceRepository EnergyDevices
        {
            get
            {
                return new EnergyDeviceRepository(Context);
            }
        }

        public IAirInsideDeviceRepository AirInsideDevices  {
            get
            {
                return new AirInsideDeviceRepository(Context);
            }
        }
        public IAirOutsideDeviceRepository AirOutsideDevices  {
            get
            {
                return new AirOutsideDeviceRepository(Context);
            }
        }


        public async Task<int> SaveChangesAsync()
        {
            try
            {
                return await Context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Logger.Error(e, "An error occured during saving changes");
                throw;
            }
            
        }

        //public IVisualsRepository Visuals
        //{
        //    get
        //    {
        //        return new VisualsRepository(Context);
        //    }
        //}

    }
}
