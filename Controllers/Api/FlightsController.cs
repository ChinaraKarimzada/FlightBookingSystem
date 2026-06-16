using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using FlightBookingSystem.Models;
using FlightBookingSystem.Services;

namespace FlightBookingSystem.Controllers
{
    public class FlightsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ISeatService _seatService;

        public FlightsController(ApplicationDbContext context, ISeatService seatService)
        {
            _context = context;
            _seatService = seatService;
        }

        // GET: Flights (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var flights = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Seats)
                .OrderByDescending(f => f.DepartureTime)
                .ToListAsync();
            return View(flights);
        }

        // GET: Flights/Search (Public)
        public async Task<IActionResult> Search(string? from, string? to, DateTime? date, string? airline)
        {
            var query = _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Seats)
                .Where(f => f.DepartureTime > DateTime.Now)
                .AsQueryable();

            if (!string.IsNullOrEmpty(from))
            {
                query = query.Where(f => f.Origin.ToLower().Contains(from.ToLower()));
                ViewBag.From = from;
            }

            if (!string.IsNullOrEmpty(to))
            {
                query = query.Where(f => f.Destination.ToLower().Contains(to.ToLower()));
                ViewBag.To = to;
            }

            if (date.HasValue)
            {
                var searchDate = date.Value.Date;
                query = query.Where(f => f.DepartureTime.Date == searchDate);
                ViewBag.Date = date.Value.ToString("yyyy-MM-dd");
            }

            if (!string.IsNullOrEmpty(airline))
            {
                query = query.Where(f => f.Airline!.Name.ToLower().Contains(airline.ToLower()));
                ViewBag.Airline = airline;
            }

            var flights = await query
                .OrderBy(f => f.DepartureTime)
                .ToListAsync();

            ViewBag.SearchPerformed = !string.IsNullOrEmpty(from) || !string.IsNullOrEmpty(to) || date.HasValue || !string.IsNullOrEmpty(airline);

            return View(flights);
        }

        // GET: Flights/Details/5 (Public)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Seats)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (flight == null)
            {
                return NotFound();
            }

            return View(flight);
        }

        // GET: Flights/Create (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name");
            ViewBag.Aircrafts = new SelectList(await _context.Aircrafts.Include(a => a.Airline).ToListAsync(), "Id", "Model");
            return View();
        }

        // POST: Flights/Create (Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,FlightNumber,Origin,Destination,DepartureTime,ArrivalTime,TotalSeats,AircraftId,AirlineId")] Flight flight)
        {
            if (ModelState.IsValid)
            {
                _context.Add(flight);
                await _context.SaveChangesAsync();

                // Generate seats for this flight
                await _seatService.GenerateSeatsForFlight(flight.Id);

                TempData["Success"] = "Flight created successfully with seats generated!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name", flight.AirlineId);
            ViewBag.Aircrafts = new SelectList(await _context.Aircrafts.Include(a => a.Airline).ToListAsync(), "Id", "Model", flight.AircraftId);
            return View(flight);
        }

        // GET: Flights/Edit/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = await _context.Flights.FindAsync(id);
            if (flight == null)
            {
                return NotFound();
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name", flight.AirlineId);
            ViewBag.Aircrafts = new SelectList(await _context.Aircrafts.Include(a => a.Airline).ToListAsync(), "Id", "Model", flight.AircraftId);
            return View(flight);
        }

        // POST: Flights/Edit/5 (Admin only)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FlightNumber,Origin,Destination,DepartureTime,ArrivalTime,TotalSeats,AircraftId,AirlineId")] Flight flight)
        {
            if (id != flight.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(flight);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Flight updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlightExists(flight.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name", flight.AirlineId);
            ViewBag.Aircrafts = new SelectList(await _context.Aircrafts.Include(a => a.Airline).ToListAsync(), "Id", "Model", flight.AircraftId);
            return View(flight);
        }

        // GET: Flights/Delete/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = await _context.Flights
                .Include(f => f.Aircraft)
                .Include(f => f.Airline)
                .Include(f => f.Bookings)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (flight == null)
            {
                return NotFound();
            }

            return View(flight);
        }

        // POST: Flights/Delete/5 (Admin only)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var flight = await _context.Flights
                .Include(f => f.Bookings)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (flight == null)
            {
                TempData["Error"] = "Flight not found.";
                return RedirectToAction(nameof(Index));
            }

            if (flight.Bookings.Any())
            {
                TempData["Error"] = $"Cannot delete flight {flight.FlightNumber}. It has {flight.Bookings.Count} booking(s).";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Flights.Remove(flight);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Flight {flight.FlightNumber} has been deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting flight: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FlightExists(int id)
        {
            return _context.Flights.Any(e => e.Id == id);
        }
    }
}