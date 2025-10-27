namespace CarParkApi.Models
{
    public class ParkRequest
    {
        public required string VehicleReg { get; set; }
        public int VehicleType { get; set; }
    }
}
