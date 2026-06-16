using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using FlightBookingSystem.DTOs;
using FlightBookingSystem.Models;
using System.Security.Claims;

namespace FlightBookingSystem.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: api/bookings
        [HttpPost]
        public async Task<ActionResult<BookingDto>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            // Use transaction to prevent double booking
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Check if flight exists
                var flight = await _context.Flights
                    .Include(f => f.Airline)
                    .FirstOrDefaultAsync(f => f.Id == createBookingDto.FlightId);

                if (flight == null)
                {
                    return NotFound(new { message = "Flight not found" });
                }

                // Check if seat exists and is available
                var seat = await _context.Seats
                    .FirstOrDefaultAsync(s => 
                        s.FlightId == createBookingDto.FlightId && 
                        s.SeatNumber == createBookingDto.SeatNumber);

                if (seat == null)
                {
                    return NotFound(new { message = "Seat not found" });
                }

                if (seat.IsBooked)
                {
                    return BadRequest(new { message = "Seat is already booked" });
                }

                // Check if user already has a booking for this flight
                var existingBooking = await _context.Bookings
                    .AnyAsync(b => b.UserId == userId && b.FlightId == createBookingDto.FlightId);

                if (existingBooking)
                {
                    return BadRequest(new { message = "You already have a booking for this flight" });
                }

                // Create booking
                var booking = new Booking
                {
                    UserId = userId,
                    FlightId = createBookingDto.FlightId,
                    SeatNumber = createBookingDto.SeatNumber,
                    BookingDate = DateTime.UtcNow
                };

                _context.Bookings.Add(booking);

                // Mark seat as booked
               seat!.IsBooked = true;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Return booking details
                var bookingDto = new BookingDto
                {
                    Id = booking.Id,
                    UserId = booking.UserId,
                    FlightId = booking.FlightId,
                    FlightNumber = flight.FlightNumber,
                    Origin = flight.Origin,
                    Destination = flight.Destination,
                    DepartureTime = flight.DepartureTime,
                    SeatNumber = booking.SeatNumber,
                    BookingDate = booking.BookingDate,
                    AirlineName = flight.Airline?.Name
                };

                return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, bookingDto);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "An error occurred while creating the booking", error = ex.Message });
            }
        }

        // GET: api/bookings/my
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<BookingDto>>> GetMyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var bookings = await _context.Bookings
                .Where(b => b.UserId == userId)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    FlightId = b.FlightId,
                    FlightNumber = b.Flight!.FlightNumber,
                    Origin = b.Flight.Origin,
                    Destination = b.Flight.Destination,
                    DepartureTime = b.Flight.DepartureTime,
                    SeatNumber = b.SeatNumber,
                    BookingDate = b.BookingDate,
                    AirlineName = b.Flight.Airline!.Name
                })
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return Ok(bookings);
        }

        // GET: api/bookings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDto>> GetBooking(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var booking = await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Where(b => b.Id == id)
                .Select(b => new BookingDto
                {
                    Id = b.Id,
                    UserId = b.UserId,
                    FlightId = b.FlightId,
                    FlightNumber = b.Flight!.FlightNumber,
                    Origin = b.Flight.Origin,
                    Destination = b.Flight.Destination,
                    DepartureTime = b.Flight.DepartureTime,
                    SeatNumber = b.SeatNumber,
                    BookingDate = b.BookingDate,
                    AirlineName = b.Flight.Airline!.Name
                })
                .FirstOrDefaultAsync();

            if (booking == null)
            {
                return NotFound(new { message = "Booking not found" });
            }

            // Only allow user to view their own booking (unless admin)
            if (booking.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return Ok(booking);
        }

        // DELETE: api/bookings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.Flight)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                return NotFound(new { message = "Booking not found" });
            }

            // Only allow user to cancel their own booking (unless admin)
            if (booking.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            // Check if flight has already departed
            if (booking.Flight!.DepartureTime < DateTime.UtcNow)
            {
                return BadRequest(new { message = "Cannot cancel booking for a flight that has already departed" });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Free up the seat
                var seat = await _context.Seats
                    .FirstOrDefaultAsync(s => 
                        s.FlightId == booking.FlightId && 
                        s.SeatNumber == booking.SeatNumber);

                if (seat != null)
                {
                    seat.IsBooked = false;
                }

                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { message = "Booking cancelled successfully" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "An error occurred while cancelling the booking", error = ex.Message });
            }
        }
    }
}