using System.ComponentModel.DataAnnotations;
using CentralAPI;
using DBContext.Model;
using DBContext.Repository.Impl;
using Microsoft.AspNetCore.Mvc;
using Services;
using String = System.String;

namespace CentralAPI.Controllers;

public class AirOutsideDeviceController : BaseController<AirOutsideDevice>
{
    
    IEnergyDeviceService _energyDeviceService;
    
    // GET
    public AirOutsideDeviceController(IGlobalService service, IHttpContextAccessor accessor) : base(service.AirOutsideDeviceService, accessor)
    {
        _energyDeviceService = service.EnergyDeviceService;
    }
    
    
    [HttpGet("GetByDeviceID/{DeviceID}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<EnergyDevice> GetByDeviceID([Required] String DeviceID)
    {
        return await _energyDeviceService.FindByDeviceIDAsync(DeviceID);
    }
    
 
    
}