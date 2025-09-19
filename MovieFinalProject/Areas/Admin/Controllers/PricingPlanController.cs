using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieFinalProject.Areas.Admin.Controllers;
using MovieFinalProject.DataAccessLayer;
using MovieFinalProject.DataContext.Entities;

public class PricingPlanController : AdminController
{
    private readonly AppDbContext _context;

    public PricingPlanController(AppDbContext context)
    {
        _context = context;
    }

    // -------------------- INDEX --------------------
    public async Task<IActionResult> Index()
    {
        var plans = await _context.PricingPlans
            .Include(p => p.Features)
            .ToListAsync();
        return View(plans);
    }

    // -------------------- CREATE --------------------
    // GET
    public IActionResult Create()
    {
        return View();
    }

    // POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PricingPlan plan)
    {
        if (!ModelState.IsValid) return View(plan);

        _context.PricingPlans.Add(plan);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // -------------------- EDIT --------------------
    // GET
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _context.PricingPlans
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan == null) return NotFound();
        return View(plan);
    }

    // POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PricingPlan plan)
    {
        if (id != plan.Id) return NotFound();
        if (!ModelState.IsValid) return View(plan);

        try
        {
            _context.PricingPlans.Update(plan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.PricingPlans.AnyAsync(p => p.Id == id))
                return NotFound();
            throw;
        }
    }

    // -------------------- DELETE PLAN --------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePlan(int id)
    {
        var plan = await _context.PricingPlans
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan == null) return NotFound();

        _context.PricingPlans.Remove(plan);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // -------------------- FEATURES --------------------
    // Add Feature via AJAX
    [HttpPost]
    public async Task<JsonResult> AddFeature([FromBody] PricingFeature feature)
    {
        if (feature == null || string.IsNullOrWhiteSpace(feature.Description))
            return Json(new { success = false, error = "Feature boşdur" });

        var plan = await _context.PricingPlans
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Id == feature.PlanId);

        if (plan == null)
            return Json(new { success = false, error = "Plan tapılmadı" });

        plan.Features.Add(feature);
        await _context.SaveChangesAsync();

        return Json(new { success = true, featureId = feature.Id });
    }

    // Edit Feature
    [HttpPost]
    public async Task<JsonResult> EditFeature([FromBody] PricingFeature feature)
    {
        var existing = await _context.PricingFeatures.FindAsync(feature.Id);
        if (existing == null)
            return Json(new { success = false, error = "Feature tapılmadı" });

        existing.Description = feature.Description;
        existing.IsAvailable = feature.IsAvailable;
        await _context.SaveChangesAsync();

        return Json(new { success = true });
    }

    // Delete Feature
    [HttpPost]
    public async Task<JsonResult> DeleteFeature([FromBody] DeleteDto data)
    {
        var feature = await _context.PricingFeatures.FindAsync(data.Id);
        if (feature == null)
            return Json(new { success = false, error = "Feature tapılmadı" });

        _context.PricingFeatures.Remove(feature);
        await _context.SaveChangesAsync();
        return Json(new { success = true });
    }

    public class DeleteDto
    {
        public int Id { get; set; }
    }
}
