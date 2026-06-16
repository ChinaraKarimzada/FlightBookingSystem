using FlightBookingSystem.Data;
using FlightBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FlightBookingSystem.Services
{
    public interface ISeatService
    {
        Task GenerateSeatsForFlight(int flightId);
        Task<bool> IsSeatAvailable(int flightId, string seatNumber);
        Task<int> GetAvailableSeatsCount(int flightId);
    }

    public class SeatService : ISeatService
    {
        private readonly ApplicationDbContext _context;

        public SeatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task GenerateSeatsForFlight(int flightId)
        {
            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Seats)
                .FirstOrDefaultAsync(f => f.Id == flightId);

            if (flight == null)
            {
                throw new ArgumentException("Flight not found");
            }

            // Only generate seats if they don't exist
            if (flight.Seats.Any())
            {
                return;
            }

            var seats = new List<Seat>();
            var seatCapacity = flight.Aircraft?.SeatCapacity ?? flight.TotalSeats;

            // Generate seat numbers (e.g., 1A, 1B, 1C, 2A, 2B, 2C, etc.)
            var seatsPerRow = 6; // Common configuration: A, B, C, D, E, F
            var rows = (int)Math.Ceiling((double)seatCapacity / seatsPerRow);
            
            var seatLetters = new[] { "A", "B", "C", "D", "E", "F" };
            var seatCount = 0;

            for (int row = 1; row <= rows && seatCount < seatCapacity; row++)
            {
                for (int col = 0; col < seatsPerRow && seatCount < seatCapacity; col++)
                {
                    seats.Add(new Seat
                    {
                        FlightId = flightId,
                        SeatNumber = $"{row}{seatLetters[col]}",
                        IsBooked = false
                    });
                    seatCount++;
                }
            }

            _context.Seats.AddRange(seats);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsSeatAvailable(int flightId, string seatNumber)
        {
            var seat = await _context.Seats
                .FirstOrDefaultAsync(s => s.FlightId == flightId && s.SeatNumber == seatNumber);

            return seat != null && !seat.IsBooked;
        }

        public async Task<int> GetAvailableSeatsCount(int flightId)
        {
            return await _context.Seats
                .CountAsync(s => s.FlightId == flightId && !s.IsBooked);
        }
    }
}
/*```

**Explanation**:

**Interface `ISeatService`**: Defines contract (for dependency injection)

**Methods**:

1. **`GenerateSeatsForFlight`**: 
   - Automatically creates seats when flight is created
   - Uses 6-seat-per-row layout (A, B, C, D, E, F)
   - Example: For 180 seats → Creates 1A to 30F
   - Only generates if seats don't exist already

2. **`IsSeatAvailable`**:
   - Checks if specific seat exists and is not booked
   - Used before allowing booking

3. **`GetAvailableSeatsCount`**:
   - Counts how many seats are still available
   - Used for displaying availability

**Seat Numbering Logic**:
```
Row 1: 1A, 1B, 1C, 1D, 1E, 1F
Row 2: 2A, 2B, 2C, 2D, 2E, 2F
...
Row 30: 30A, 30B, 30C, 30D, 30E, 30F */