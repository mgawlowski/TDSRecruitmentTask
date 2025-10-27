using CarParkApi.DbContexts;
using CarParkApi.Models;
using CarParkApi.Services;
using Microsoft.EntityFrameworkCore;

namespace CarParkApi.UnitTests
{
    public class ParkingSpaceServiceTests
    {
        private ParkingDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ParkingDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

            return new ParkingDbContext(options);
        }

        [Fact]
        public void GetStatus_ReturnsCorrectCounts()
        {
            using var context = CreateInMemoryDbContext();
            context.ParkingSpaces.AddRange(new List<ParkingSpace>
            {
                new ParkingSpace { SpaceNumber = 1, VehicleReg = null },
                new ParkingSpace { SpaceNumber = 2, VehicleReg = "car" },
                new ParkingSpace { SpaceNumber = 3, VehicleReg = null }
            });
            context.SaveChanges();
            var service = new ParkingSpaceService(context);

            var (available, occupied) = service.GetStatus();

            Assert.Equal(2, available);
            Assert.Equal(1, occupied);
        }

        [Fact]
        public void Park_ReturnNumberOfFirstSpaceAvailable()
        {
            using var context = CreateInMemoryDbContext();
            context.ParkingSpaces.AddRange(new List<ParkingSpace>
            {
                new ParkingSpace { SpaceNumber = 1, VehicleReg = "car" },
                new ParkingSpace { SpaceNumber = 2, VehicleReg = null },
                new ParkingSpace { SpaceNumber = 3, VehicleReg = null }
            });
            context.SaveChanges();
            var service = new ParkingSpaceService(context);

            var spaceNumber = service.Park("van", 3, DateTime.Now);

            Assert.Equal(2, spaceNumber);
        }

        [Fact]
        public void Park_ThrowsExceptionWhenVehicleAlreadyParked()
        {
            using var context = CreateInMemoryDbContext();
            context.ParkingSpaces.AddRange(new List<ParkingSpace>
            {
                new ParkingSpace { SpaceNumber = 1, VehicleReg = "car" },
                new ParkingSpace { SpaceNumber = 2, VehicleReg = null }
            });
            context.SaveChanges();
            var service = new ParkingSpaceService(context);

            Assert.ThrowsAny<Exception>(() => service.Park("car", 1, DateTime.Now));
        }

        [Fact]
        public void Park_ThrowsExceptionWhenNoSpaceAvailable()
        {
            using var context = CreateInMemoryDbContext();
            context.ParkingSpaces.AddRange(new List<ParkingSpace>
            {
                new ParkingSpace { SpaceNumber = 1, VehicleReg = "car" },
                new ParkingSpace { SpaceNumber = 2, VehicleReg = "motorbike" }
            });
            context.SaveChanges();
            var service = new ParkingSpaceService(context);

            Assert.ThrowsAny<Exception>(() => service.Park("van", 1, DateTime.Now));
        }
    }
}