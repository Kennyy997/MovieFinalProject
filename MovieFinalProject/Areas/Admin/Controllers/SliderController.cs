using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class SliderController : AdminController
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.Include(s => s.Genres).ToListAsync();
            return View(sliders);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.Genres = _context.Genres.ToList();
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider slider)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Genres = _context.Genres.ToList();
                return View(slider);
            }

            if (slider.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
                string filePath = Path.Combine(_env.WebRootPath, "uploads/sliders", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await slider.ImageFile.CopyToAsync(stream);
                }

                slider.ImageUrl = "/uploads/sliders/" + fileName;
            }

            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();

            ViewBag.Genres = _context.Genres.ToList();
            return View(slider);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Slider slider)
        {
            if (id != slider.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewBag.Genres = _context.Genres.ToList();
                return View(slider);
            }

            var dbSlider = await _context.Sliders.FindAsync(id);
            if (dbSlider == null) return NotFound();

            dbSlider.Title = slider.Title;
            dbSlider.Description = slider.Description;
            dbSlider.Rating = slider.Rating;
            dbSlider.GenresId = slider.GenresId;

            if (slider.ImageFile != null)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/sliders");
                Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await slider.ImageFile.CopyToAsync(stream);
                }

                dbSlider.ImageUrl = "/uploads/sliders/" + fileName;
            }

            _context.Update(dbSlider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var slider = await _context.Sliders.Include(s => s.Genres)
                                               .FirstOrDefaultAsync(s => s.Id == id);
            if (slider == null) return NotFound();
            return View(slider);
        }

        // DELETE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();

            if (!string.IsNullOrEmpty(slider.ImageUrl))
            {
                string filePath = Path.Combine(_env.WebRootPath, slider.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
            }

            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}