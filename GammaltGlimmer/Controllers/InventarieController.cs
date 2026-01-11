using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using GammaltGlimmer.Data;
using GammaltGlimmer.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GammaltGlimmer.Controllers
{
    [Authorize]
    public class InventarieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventarieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inventarie
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // VG-LOGIK: Enkel check om man är admin via roll eller mejladress
            bool arChef = User.IsInRole("Admin") || (User.Identity?.Name?.Contains("admin") ?? false);

            if (arChef)
            {
                return View(await _context.Forsaljningsobjekt.ToListAsync());
            }
            else
            {
                return View(await _context.Forsaljningsobjekt.Where(x => x.SaljarId == userId).ToListAsync());
            }
        }

        // GET: Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Forsaljningsobjekt objekt)
        {
            if (objekt.Utgangspris < objekt.Inkopspris)
            {
                ModelState.AddModelError("Utgangspris", "Utgångspriset får inte vara lägre än inköpspriset!");
            }

            if (ModelState.IsValid)
            {
                objekt.SaljarId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                objekt.ArSald = false;
                
                _context.Add(objekt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(objekt);
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var objekt = await _context.Forsaljningsobjekt.FindAsync(id);
            if (objekt == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool arChef = User.IsInRole("Admin") || (User.Identity?.Name?.Contains("admin") ?? false);

            if (objekt.SaljarId != userId && !arChef)
            {
                return Forbid();
            }

            return View(objekt);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Forsaljningsobjekt objekt)
        {
            if (id != objekt.Id) return NotFound();

            if (objekt.Utgangspris < objekt.Inkopspris)
            {
                ModelState.AddModelError("Utgangspris", "Utgångspriset är för lågt.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var original = await _context.Forsaljningsobjekt.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                    if (original == null) return NotFound();

                    objekt.SaljarId = original.SaljarId;

                    bool arChef = User.IsInRole("Admin") || (User.Identity?.Name?.Contains("admin") ?? false);

                    if (!arChef)
                    {
                        objekt.ArSald = original.ArSald;
                        objekt.Slutpris = original.Slutpris;
                    }

                    _context.Update(objekt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Forsaljningsobjekt.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(objekt);
        }
    }
}