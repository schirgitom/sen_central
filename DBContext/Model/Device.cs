using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Model;
using Newtonsoft.Json;

namespace DBContext.Model;

public abstract class Device : Entity
{

    [Required]
    public bool Active { get; set; }

    [Required]
    public string DeviceName { get; set; }

    public System.String DeviceType { get; set; }

    public String DatabaseName { get; set; }
        
  
    
   
}