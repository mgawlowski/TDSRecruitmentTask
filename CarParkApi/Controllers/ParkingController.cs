using Microsoft.AspNetCore.Mvc;
using CarParkApi.Models;
using CarParkApi.Services;

namespace CarParkApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ParkingController : ControllerBase
    {
        private const double ExtraChargeRate = 1.00;
        private const int ExtraChargeMinutes = 5;
        private const double SmallCarMinuteRate = 0.10;
        private const double MediumCarMinuteRate = 0.20;
        private const double LargeCarMinuteRate = 0.40;

        private IParkingSpaceService _parkingSpaceService;

        public ParkingController(IParkingSpaceService parkingSpaceService)
        {
            _parkingSpaceService = parkingSpaceService;
        }

        [HttpPost]
        public ActionResult<ParkResponse> ParkVehicle([FromBody] ParkRequest request)
        {
            try
            {
                if (request.VehicleType is not (1 or 2 or 3))
                    return BadRequest("Vehicle type must be 1, 2 or 3");

                if (_parkingSpaceService.GetStatus().Available == 0)
                    return Conflict("No parking space available");

                var timeIn = DateTime.Now;
                var spaceNumber = _parkingSpaceService.Park(request.VehicleReg, request.VehicleType, timeIn);

                return Ok(new ParkResponse
                {
                    VehicleReg = request.VehicleReg,
                    SpaceNumber = spaceNumber,
                    TimeIn = timeIn
                });
            }
            catch (Exception ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpGet]
        public ActionResult<ParkingStatusResponse> GetStatus()
        {
            var status = _parkingSpaceService.GetStatus();

            return Ok(new ParkingStatusResponse
            {
                AvailableSpaces = status.Available,
                OccupiedSpaces = status.Occupied
            });
        }

        [HttpPost("exit")]
        public ActionResult<ExitResponse> ExitVehicle([FromBody] ExitRequest request)
        {
            try
            {
                var timeOut = DateTime.Now;
                var vacateResult = _parkingSpaceService.Vacate(request.VehicleReg);

                return Ok(new ExitResponse
                {
                    VehicleReg = request.VehicleReg,
                    VehicleCharge = CalculateChargeAmount(vacateResult.TimeIn, timeOut, vacateResult.VehicleType),
                    TimeIn = vacateResult.TimeIn,
                    TimeOut = timeOut
                });
            }
            catch (Exception ex)
            {
                return Conflict(ex.Message);
            }
        }

        private static double CalculateChargeAmount(DateTime timeIn, DateTime timeOut, int vehicleType)
        {
            double minuteRate = vehicleType switch
            {
                1 => SmallCarMinuteRate,
                2 => MediumCarMinuteRate,
                3 => LargeCarMinuteRate,
                _ => throw new ArgumentException("Invalid vehicle type")
            };

            var duration = timeOut - timeIn;
            var durationMinutes = (int)Math.Ceiling(duration.TotalMinutes);

            var baseCharge = durationMinutes * minuteRate;
            var extraCharge = (durationMinutes / ExtraChargeMinutes) * ExtraChargeRate;

            return baseCharge + extraCharge;
        }
    }
}
