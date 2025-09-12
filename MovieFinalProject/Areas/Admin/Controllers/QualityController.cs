using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class QualityController : AdminController
    {
        private readonly AppDbContext _context;

        public QualityController(AppDbContext context)
        {
            _context = context;
        }

        // Index - List
        public async Task<IActionResult> Index()
        {
            var qualities = await _context.Qualitys.ToListAsync();
            return View(qualities);
        }

        // Details
        public async Task<IActionResult> Details(int id)
        {
            var quality = await _context.Qualitys.FindAsync(id);
            if (quality == null) return NotFound();
            return View(quality);
        }

        // Create GET
        public IActionResult Create()
        {
            return View();
        }

        // Create POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Quality quality)
        {
            if (ModelState.IsValid)
            {
                _context.Qualitys.Add(quality);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(quality);
        }

        // Edit GET
        public async Task<IActionResult> Edit(int id)
        {
            var quality = await _context.Qualitys.FindAsync(id);
            if (quality == null) return NotFound();
            return View(quality);
        }

        // Edit POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Quality quality)
        {
            if (id != quality.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(quality);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(quality);
        }

        // Delete GET
        public async Task<IActionResult> Delete(int id)
        {
            var quality = await _context.Qualitys.FindAsync(id);
            if (quality == null) return NotFound();
            return View(quality);
        }

        // Delete POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var quality = await _context.Qualitys.FindAsync(id);
            if (quality != null)
            {
                _context.Qualitys.Remove(quality);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
