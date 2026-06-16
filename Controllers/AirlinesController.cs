using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using FlightBookingSystem.Models;

namespace FlightBookingSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AirlinesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AirlinesController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Airlines
        public async Task<IActionResult> Index()
        {
            var airlines = await _context.Airlines.ToListAsync();
            return View(airlines);
        }

        // GET: Airlines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var airline = await _context.Airlines
                .Include(a => a.Aircrafts)
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (airline == null)
            {
                return NotFound();
            }

            return View(airline);
        }

        // GET: Airlines/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Airlines/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Country,LogoUrl,TailDesign")] Airline airline, 
            IFormFile? logoFile, IFormFile? tailFile)
        {
            if (ModelState.IsValid)
            {
                // Handle logo upload
                if (logoFile != null && logoFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "airlines");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = $"{Guid.NewGuid()}_{logoFile.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await logoFile.CopyToAsync(fileStream);
                    }
                    
                    airline.LogoUrl = $"/images/airlines/{uniqueFileName}";
                }

                // Handle tail design upload
                if (tailFile != null && tailFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "airlines");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = $"{Guid.NewGuid()}_{tailFile.FileName}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await tailFile.CopyToAsync(fileStream);
                    }
                    
                    airline.TailDesign = $"/images/airlines/{uniqueFileName}";
                }

                _context.Add(airline);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Airline created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(airline);
        }

        // GET: Airlines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var airline = await _context.Airlines.FindAsync(id);
            if (airline == null)
            {
                return NotFound();
            }
            return View(airline);
        }

        // POST: Airlines/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Country,LogoUrl,TailDesign")] Airline airline,
            IFormFile? logoFile, IFormFile? tailFile)
        {
            if (id != airline.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Handle logo upload
                    if (logoFile != null && logoFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "airlines");
                        Directory.CreateDirectory(uploadsFolder);
                        
                        var uniqueFileName = $"{Guid.NewGuid()}_{logoFile.FileName}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await logoFile.CopyToAsync(fileStream);
                        }
                        
                        airline.LogoUrl = $"/images/airlines/{uniqueFileName}";
                    }

                    // Handle tail design upload
                    if (tailFile != null && tailFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "airlines");
                        Directory.CreateDirectory(uploadsFolder);
                        
                        var uniqueFileName = $"{Guid.NewGuid()}_{tailFile.FileName}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await tailFile.CopyToAsync(fileStream);
                        }
                        
                        airline.TailDesign = $"/images/airlines/{uniqueFileName}";
                    }

                    _context.Update(airline);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Airline updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AirlineExists(airline.Id))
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
            return View(airline);
        }

        // GET: Airlines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var airline = await _context.Airlines
                .Include(a => a.Aircrafts)
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (airline == null)
            {
                return NotFound();
            }

            return View(airline);
        }

        // POST: Airlines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var airline = await _context.Airlines
                .Include(a => a.Aircrafts)
                .Include(a => a.Flights)
                .FirstOrDefaultAsync(a => a.Id == id);
                
            if (airline == null)
            {
                TempData["Error"] = "Airline not found.";
                return RedirectToAction(nameof(Index));
            }

            // Check if airline has aircrafts
            if (airline.Aircrafts.Any())
            {
                TempData["Error"] = $"Cannot delete {airline.Name}. Please delete all {airline.Aircrafts.Count} aircraft(s) first.";
                return RedirectToAction(nameof(Index));
            }

            // Check if airline has flights
            if (airline.Flights.Any())
            {
                TempData["Error"] = $"Cannot delete {airline.Name}. Please delete all {airline.Flights.Count} flight(s) first.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.Airlines.Remove(airline);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"{airline.Name} has been deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting airline: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AirlineExists(int id)
        {
            return _context.Airlines.Any(e => e.Id == id);
        }
    }
}
