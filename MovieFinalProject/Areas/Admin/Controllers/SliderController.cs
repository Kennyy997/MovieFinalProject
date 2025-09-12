using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Admin.Data;
using MovieFinalProject.Areas.Admin.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataAccessLayer.Entities;
using MovieFinalProject.Areas.Admin.Extensions;
using MovieFinalProject.Controllers;
using MovieFinalProject.DataContext;
using MovieFinalProject.DataContext.Entities;
using static MovieFinalProject.Controllers.HomeController;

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

        // ✅ Index (list all sliders)
        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.ToListAsync();
            return View(sliders);
        }

        // ✅ Create (GET)
        public IActionResult Create()
        {
            return View();
        }

        // ✅ Create (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider slider)
        {
            if (!ModelState.IsValid)
            {
                return View(slider);
            }

            // 📷 şəkil upload
            if (slider.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
                string filePath = Path.Combine(_env.WebRootPath, "uploads/sliders", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await slider.ImageFile.CopyToAsync(stream);
                }

                slider.ImageUrl = "~/uploads/sliders/" + fileName;
            }

            _context.Sliders.Add(slider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ✅ Edit (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null) return NotFound();
            return View(slider);
        }

        // ✅ Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Slider slider)
        {
            if (id != slider.Id) return NotFound();

            if (!ModelState.IsValid) return View(slider);

            var dbSlider = await _context.Sliders.FindAsync(id);
            if (dbSlider == null) return NotFound();

            // əsas field-ləri update et
            dbSlider.Title = slider.Title;
            dbSlider.Description = slider.Description;
            dbSlider.Rating = slider.Rating;

            // 📷 şəkil yenilənirsə
            if (slider.ImageFile != null)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "sliders");

                // Qovluq yoxdursa yarat
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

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

        // ✅ Details
        public async Task<IActionResult> Details(int id)
        {
            var slider = await _context.Sliders.FirstOrDefaultAsync(s => s.Id == id);
            if (slider == null) return NotFound();
            return View(slider);
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromBody] DeleteDto data)
        {
            var slider = await _context.Sliders.FindAsync(data.Id);
            if (slider == null) return NotFound();

            // Fayl silmək
            if (!string.IsNullOrEmpty(slider.ImageUrl))
            {
                string filePath = Path.Combine(_env.WebRootPath, slider.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
            }

            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
            return Ok();
        }

        public class DeleteDto { public int Id { get; set; } }
    }
}
