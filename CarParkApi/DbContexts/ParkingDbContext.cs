using Microsoft.EntityFrameworkCore;
using CarParkApi.Models;

namespace CarParkApi.DbContexts
{
    public class ParkingDbContext : DbContext
    {
        public ParkingDbContext(DbContextOptions<ParkingDbContext> options)
        : base(options)
        {
        }

        public DbSet<ParkingSpace> ParkingSpaces { get; set; }
    }
}
