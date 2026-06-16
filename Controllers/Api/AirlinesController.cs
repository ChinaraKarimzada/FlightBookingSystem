using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using FlightBookingSystem.DTOs;

namespace FlightBookingSystem.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirlinesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AirlinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/airlines
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AirlineDto>>> GetAirlines()
        {
            var airlines = await _context.Airlines
                .Select(a => new AirlineDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Country = a.Country,
                    LogoUrl = a.LogoUrl,
                    TailDesign = a.TailDesign
                })
                .ToListAsync();

            return Ok(airlines);
        }

        // GET: api/airlines/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AirlineDto>> GetAirline(int id)
        {
            var airline = await _context.Airlines
                .Where(a => a.Id == id)
                .Select(a => new AirlineDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Country = a.Country,
                    LogoUrl = a.LogoUrl,
                    TailDesign = a.TailDesign
                })
                .FirstOrDefaultAsync();

            if (airline == null)
            {
                return NotFound(new { message = "Airline not found" });
            }

            return Ok(airline);
        }

        // GET: api/airlines/5/flights
        [HttpGet("{id}/flights")]
        public async Task<ActionResult<IEnumerable<FlightDto>>> GetAirlineFlights(int id)
        {
            var airlineExists = await _context.Airlines.AnyAsync(a => a.Id == id);
            if (!airlineExists)
            {
                return NotFound(new { message = "Airline not found" });
            }

            var flights = await _context.Flights
                .Where(f => f.AirlineId == id)
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Seats)
                .Select(f => new FlightDto
                {
                    Id = f.Id,
                    FlightNumber = f.FlightNumber,
                    Origin = f.Origin,
                    Destination = f.Destination,
                    DepartureTime = f.DepartureTime,
                    ArrivalTime = f.ArrivalTime,
                    TotalSeats = f.TotalSeats,
                    AvailableSeats = f.Seats.Count(s => !s.IsBooked),
                    AircraftId = f.AircraftId,
                    AircraftModel = f.Aircraft!.Model,
                    AirlineId = f.AirlineId,
                    AirlineName = f.Airline!.Name,
                    AirlineLogoUrl = f.Airline.LogoUrl
                })
                .ToListAsync();

            return Ok(flights);
        }

        // GET: api/airlines/5/aircrafts
        [HttpGet("{id}/aircrafts")]
        public async Task<ActionResult<IEnumerable<AircraftDto>>> GetAirlineAircrafts(int id)
        {
            var airlineExists = await _context.Airlines.AnyAsync(a => a.Id == id);
            if (!airlineExists)
            {
                return NotFound(new { message = "Airline not found" });
            }

            var aircrafts = await _context.Aircrafts
                .Where(a => a.AirlineId == id)
                .Include(a => a.Airline)
                .Select(a => new AircraftDto
                {
                    Id = a.Id,
                    Model = a.Model,
                    Manufacturer = a.Manufacturer,
                    SeatCapacity = a.SeatCapacity,
                    TailImage = a.TailImage,
                    AirlineId = a.AirlineId,
                    AirlineName = a.Airline!.Name
                })
                .ToListAsync();

            return Ok(aircrafts);
        }
    }
}