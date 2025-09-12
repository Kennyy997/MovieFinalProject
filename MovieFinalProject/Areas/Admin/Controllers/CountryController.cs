using Microsoft.AspNetCore.Mvc;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class CountryController : AdminController
    {
        private readonly AppDbContext _context;

        public CountryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Countries
        public IActionResult Index()
        {
            var countries = _context.Countries.ToList();
            return View(countries);
        }

        // GET: Admin/Countries/Details/5
        public IActionResult Details(int id)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == id);
            if (country == null) return NotFound();

            return View(country);
        }

        // GET: Admin/Countries/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Countries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Country country)
        {
            if (ModelState.IsValid)
            {
                _context.Countries.Add(country);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        // GET: Admin/Countries/Edit/5
        public IActionResult Edit(int id)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == id);
            if (country == null) return NotFound();
            return View(country);
        }

        // POST: Admin/Countries/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Country country)
        {
            if (id != country.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Countries.Update(country);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(country);
        }

        // GET: Admin/Countries/Delete/5
        public IActionResult Delete(int id)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == id);
            if (country == null) return NotFound();

            return View(country);
        }

        // POST: Admin/Countries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var country = _context.Countries.FirstOrDefault(c => c.Id == id);
            if (country == null) return NotFound();

            _context.Countries.Remove(country);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
