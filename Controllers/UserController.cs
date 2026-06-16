using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using System.Security.Claims;

namespace FlightBookingSystem.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: User/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get user's bookings
            var myBookings = await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Aircraft)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            // Get upcoming flights (available for booking)
            var upcomingFlights = await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Aircraft)
                .Include(f => f.Seats)
                .Where(f => f.DepartureTime > DateTime.Now)
                .OrderBy(f => f.DepartureTime)
                .Take(6)
                .ToListAsync();

            // Get statistics
            var totalBookings = await _context.Bookings
                .CountAsync(b => b.UserId == userId);

            var upcomingBookings = await _context.Bookings
                .Include(b => b.Flight)
                .Where(b => b.UserId == userId && b.Flight!.DepartureTime > DateTime.Now)
                .CountAsync();

            ViewBag.MyBookings = myBookings;
            ViewBag.UpcomingFlights = upcomingFlights;
            ViewBag.TotalBookings = totalBookings;
            ViewBag.UpcomingBookings = upcomingBookings;
            ViewBag.UserName = User.Identity?.Name;

            return View();
        }
    }
}