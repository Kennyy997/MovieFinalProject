
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Areas.Admin.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;

namespace MovieFinalProject.Areas.Admin.Controllers
{
    public class GenreController : AdminController
    {
        private readonly AppDbContext _dbContext;

        public GenreController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        } 

        public IActionResult Index()
        {
            var categories = _dbContext.Genres.ToList();
            return View(categories);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Genre category)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Genres.Add(category);
                _dbContext.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(category);
        }
        public IActionResult Edit(int id)
        {
            var category = _dbContext.Genres.Find(id);
            if (category == null) return NotFound();
            return View(category);
        }


        [HttpPost]
        public IActionResult Edit(Genre category)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Genres.Update(category);
                _dbContext.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(category);
        }


        public IActionResult Details(int id)
        {
            var category = _dbContext.Genres.Find(id);
            if (category == null) return NotFound();
            return View(category);
        }


        [HttpPost]
        public IActionResult Delete(int id)
        {
            var category = _dbContext.Genres.Find(id);
            if (category == null) return NotFound();

            _dbContext.Genres.Remove(category);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
