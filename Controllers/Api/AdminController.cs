using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;

namespace FlightBookingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // Get statistics
            var totalAirlines = await _context.Airlines.CountAsync();
            var totalAircrafts = await _context.Aircrafts.CountAsync();
            var totalFlights = await _context.Flights.CountAsync();
            var totalBookings = await _context.Bookings.CountAsync();

            // Get upcoming flights
            var upcomingFlights = await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Aircraft)
                .Where(f => f.DepartureTime > DateTime.Now)
                .OrderBy(f => f.DepartureTime)
                .Take(5)
                .ToListAsync();

            // Get recent bookings
            var recentBookings = await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.User)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalAirlines = totalAirlines;
            ViewBag.TotalAircrafts = totalAircrafts;
            ViewBag.TotalFlights = totalFlights;
            ViewBag.TotalBookings = totalBookings;
            ViewBag.UpcomingFlights = upcomingFlights;
            ViewBag.RecentBookings = recentBookings;

            return View();
        }
    }
}