using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using FlightBookingSystem.Models;

namespace FlightBookingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AircraftsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AircraftsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Aircrafts
        public async Task<IActionResult> Index()
        {
            var aircrafts = await _context.Aircrafts
                .Include(a => a.Airline)
                .ToListAsync();
            return View(aircrafts);
        }

        // GET: Aircrafts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aircraft = await _context.Aircrafts
                .Include(a => a.Airline)
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (aircraft == null)
            {
                return NotFound();
            }

            return View(aircraft);
        }

        // GET: Aircrafts/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: Aircrafts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Model,Manufacturer,SeatCapacity,AirlineId")] Aircraft aircraft)
        {
            if (ModelState.IsValid)
            {
                _context.Add(aircraft);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Aircraft created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name", aircraft.AirlineId);
            return View(aircraft);
        }

        // GET: Aircrafts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aircraft = await _context.Aircrafts.FindAsync(id);
            if (aircraft == null)
            {
                return NotFound();
            }
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name", aircraft.AirlineId);
            return View(aircraft);
        }

        // POST: Aircrafts/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Model,Manufacturer,SeatCapacity,AirlineId")] Aircraft aircraft)
        {
            if (id != aircraft.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(aircraft);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Aircraft updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AircraftExists(aircraft.Id))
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
            ViewBag.Airlines = new SelectList(await _context.Airlines.ToListAsync(), "Id", "Name", aircraft.AirlineId);
            return View(aircraft);
        }

        // GET: Aircrafts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aircraft = await _context.Aircrafts
                .Include(a => a.Airline)
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (aircraft == null)
            {
                return NotFound();
            }

            return View(aircraft);
        }

        // POST: Aircrafts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aircraft = await _context.Aircrafts
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (aircraft == null)
            {
                TempData["Error"] = "Aircraft not found.";
                return RedirectToAction(nameof(Index));
            }

            // Check if aircraft has flights
            if (aircraft.Flights.Any())
            {
                TempData["Error"] = $"Cannot delete {aircraft.Model}. Please delete all {aircraft.Flights.Count} flight(s) first.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Aircrafts.Remove(aircraft);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{aircraft.Model} has been deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting aircraft: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AircraftExists(int id)
        {
            return _context.Aircrafts.Any(e => e.Id == id);
        }
    }
}