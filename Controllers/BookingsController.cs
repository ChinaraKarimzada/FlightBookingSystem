using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using System.Security.Claims;

namespace FlightBookingSystem.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings/MyBookings
        public async Task<IActionResult> MyBookings()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var bookings = await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Aircraft)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Aircraft)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (booking == null)
            {
                return NotFound();
            }

            // Only owner or admin can view
            if (booking.UserId != userId && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            return View(booking);
        }

        // POST: Bookings/Cancel/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.Flight)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
            {
                TempData["Error"] = "Booking not found.";
                return RedirectToAction(nameof(MyBookings));
            }

            // Only owner or admin can cancel
            if (booking.UserId != userId && !User.IsInRole("Admin"))
            {
                TempData["Error"] = "You don't have permission to cancel this booking.";
                return RedirectToAction(nameof(MyBookings));
            }

            // Cannot cancel if flight already departed
            if (booking.Flight!.DepartureTime <= DateTime.Now)
            {
                TempData["Error"] = "Cannot cancel booking for a flight that has already departed.";
                return RedirectToAction(nameof(MyBookings));
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Free the seat
                var seat = await _context.Seats
                    .FirstOrDefaultAsync(s => s.FlightId == booking.FlightId && s.SeatNumber == booking.SeatNumber);

                if (seat != null)
                {
                    seat.IsBooked = false;
                }

                // Delete booking
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Booking cancelled successfully!";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = $"Error cancelling booking: {ex.Message}";
            }

            return RedirectToAction(nameof(MyBookings));
        }
    }
}