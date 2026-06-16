using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using System.Diagnostics;

namespace FlightBookingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Get featured airlines
            var airlines = await _context.Airlines
                .Take(4)
                .ToListAsync();

            // Get upcoming flights
            var upcomingFlights = await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Aircraft)
                .Include(f => f.Seats)
                .Where(f => f.DepartureTime > DateTime.Now)
                .OrderBy(f => f.DepartureTime)
                .Take(6)
                .ToListAsync();

            // Get statistics
            var totalFlights = await _context.Flights
                .Where(f => f.DepartureTime > DateTime.Now)
                .CountAsync();
            
            var totalAirlines = await _context.Airlines.CountAsync();

            ViewBag.Airlines = airlines;
            ViewBag.UpcomingFlights = upcomingFlights;
            ViewBag.TotalFlights = totalFlights;
            ViewBag.TotalAirlines = totalAirlines;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}