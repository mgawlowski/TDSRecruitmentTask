namespace CarParkApi.Services
{
    public interface IParkingSpaceService
    {
        (int Available, int Occupied) GetStatus();
        int Park(string vehicleReg, int vehicleType, DateTime timeIn);
        (DateTime TimeIn, int VehicleType) Vacate(string vehicleReg);
    }
}