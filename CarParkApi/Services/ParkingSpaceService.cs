using CarParkApi.DbContexts;

namespace CarParkApi.Services
{
    public class ParkingSpaceService : IParkingSpaceService
    {
        private readonly ParkingDbContext _context;

        public ParkingSpaceService(ParkingDbContext context)
        {
            _context = context;
        }

        public (int Available, int Occupied) GetStatus()
        {
            var total = _context.ParkingSpaces.Count();
            var available = _context.ParkingSpaces.Where(_ => _.VehicleReg == null).Count();

            return (available, total - available);
        }

        public int Park(string vehicleReg, int vehicleType, DateTime timeIn)
        {
            if (_context.ParkingSpaces.Any(_ => _.VehicleReg == vehicleReg))
                throw new Exception("Vehicle already parked");

            var space = _context.ParkingSpaces.FirstOrDefault(_ => string.IsNullOrEmpty(_.VehicleReg))
                ?? throw new Exception ("No parking space available");

            space.VehicleReg = vehicleReg;
            space.VehicleType = vehicleType;
            space.TimeIn = timeIn;

            _context.SaveChanges();

            return space.SpaceNumber;
        }

        public (DateTime TimeIn, int VehicleType) Vacate(string vehicleReg)
        {
            var space = _context.ParkingSpaces.FirstOrDefault(_ => _.VehicleReg == vehicleReg)
                ?? throw new Exception("Vehicle not found");

            var result = (space.TimeIn!.Value, space.VehicleType!.Value);

            space.VehicleReg = null;
            space.VehicleType = null;
            space.TimeIn = null;

            _context.SaveChanges();

            return result;
        }
    }
}
