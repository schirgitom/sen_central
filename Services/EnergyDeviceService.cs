using System.Formats.Tar;
using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using DBContext.UnitOfWork;
using Services.Models.Response.Basis;
using String = System.String;

namespace Services;

public class EnergyDeviceService :  Service<EnergyDevice>, IEnergyDeviceService
{
    
    IEnergyDeviceRepository Repository;
    
    public EnergyDeviceService(IUnitOfWork uow, IEnergyDeviceRepository repo) : base(uow, repo)
    {
        this.Repository = repo;
    }

    public override async Task<bool> Validate(EnergyDevice entry)
    {
        if (entry != null)
        {
           
            
            if (String.IsNullOrEmpty(entry.DeviceID))
            {
                validationDictionary.Errors.Add("Empty", "Device ID is required.");   
            }
        }
        else
        {
            validationDictionary.Errors.Add("Empty", "Heat Device is required.");   
        }

        return validationDictionary.IsValid;
    }

    public override async Task<ItemResponseModel<EnergyDevice>> CreateHandler(EnergyDevice entry)
    {
        ItemResponseModel<EnergyDevice> response = new ItemResponseModel<EnergyDevice>();
        EnergyDevice cust = await Repository.CreateAsync(entry);

        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }

    public override async Task<ItemResponseModel<EnergyDevice>> UpdateHandler(int id, EnergyDevice entry)
    {
        ItemResponseModel<EnergyDevice> response = new ItemResponseModel<EnergyDevice>();
        entry.ID = id;
        EnergyDevice cust = await Repository.Update(entry);
        
        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }
    
    public Task<EnergyDevice> FindByDeviceIDAsync(string deviceid)
    {
        return Repository.FindByDeviceIDAsync(deviceid);
    }
    
   
}