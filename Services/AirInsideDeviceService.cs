using System.Formats.Tar;
using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using DBContext.UnitOfWork;
using Services.Models.Response.Basis;
using String = System.String;

namespace Services;

public class AirInsideDeviceService :  Service<AirInsideDevice>, IAirInsideDeviceService
{
    
    IAirInsideDeviceRepository Repository;
    
    public AirInsideDeviceService(IUnitOfWork uow, IAirInsideDeviceRepository repo) : base(uow, repo)
    {
        this.Repository = repo;
    }

    public override async Task<bool> Validate(AirInsideDevice entry)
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

    public override async Task<ItemResponseModel<AirInsideDevice>> CreateHandler(AirInsideDevice entry)
    {
        ItemResponseModel<AirInsideDevice> response = new ItemResponseModel<AirInsideDevice>();
        AirInsideDevice cust = await Repository.CreateAsync(entry);

        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }

    public override async Task<ItemResponseModel<AirInsideDevice>> UpdateHandler(int id, AirInsideDevice entry)
    {
        ItemResponseModel<AirInsideDevice> response = new ItemResponseModel<AirInsideDevice>();
        entry.ID = id;
        AirInsideDevice cust = await Repository.Update(entry);
        
        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }
    
    public Task<AirInsideDevice> FindByDeviceIDAsync(string deviceid)
    {
        return Repository.FindByDeviceIDAsync(deviceid);
    }
    
   
}