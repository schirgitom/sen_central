using System.Formats.Tar;
using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using DBContext.UnitOfWork;
using Services.Models.Response.Basis;
using String = System.String;

namespace Services;

public class AirOutsideDeviceService :  Service<AirOutsideDevice>, IAirOutsideDeviceService
{
    
    IAirOutsideDeviceRepository Repository;
    
    public AirOutsideDeviceService(IUnitOfWork uow, IAirOutsideDeviceRepository repo) : base(uow, repo)
    {
        this.Repository = repo;
    }

    public override async Task<bool> Validate(AirOutsideDevice entry)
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

    public override async Task<ItemResponseModel<AirOutsideDevice>> CreateHandler(AirOutsideDevice entry)
    {
        ItemResponseModel<AirOutsideDevice> response = new ItemResponseModel<AirOutsideDevice>();
        AirOutsideDevice cust = await Repository.CreateAsync(entry);

        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }

    public override async Task<ItemResponseModel<AirOutsideDevice>> UpdateHandler(int id, AirOutsideDevice entry)
    {
        ItemResponseModel<AirOutsideDevice> response = new ItemResponseModel<AirOutsideDevice>();
        entry.ID = id;
        AirOutsideDevice cust = await Repository.Update(entry);
        
        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }
    
    public Task<AirOutsideDevice> FindByDeviceIDAsync(string deviceid)
    {
        return Repository.FindByDeviceIDAsync(deviceid);
    }
    
   
}