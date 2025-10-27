using System.ComponentModel.DataAnnotations;

namespace CarParkApi.Models
{
    public class ParkingSpace
    {
        [Key]
        public int SpaceNumber { get; set; }
        public string? VehicleReg { get; set; }
        public int? VehicleType { get; set; }
        public DateTime? TimeIn { get; set; }
    }
}
