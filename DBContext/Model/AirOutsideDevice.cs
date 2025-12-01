using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace DBContext.Model;


[Index(nameof(DeviceID), IsUnique = true)]
public class AirOutsideDevice : Device
{
    [Required]
    [Column("DeviceID")]
    public string DeviceID { get; set; }
    
    [Required]
    [Column("Topic")]
    public string Topic { get; set; }

    
}