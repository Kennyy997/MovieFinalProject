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

    public async Task<IActionResult> Index()
    {
        var plans = await _context.PricingPlans
            .Include(p => p.Features)
            .ToListAsync();
        return View(plans);
    }

    // Create GET
    public IActionResult Create()
    {
        return View();
    }

    // Create POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PricingPlan plan)
    {
        if (ModelState.IsValid)
        {
            _context.PricingPlans.Add(plan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(plan);
    }

    // Edit GET
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _context.PricingPlans.FindAsync(id);
        if (plan == null) return NotFound();
        return View(plan);
    }

    // Edit POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PricingPlan plan)
    {
        if (id != plan.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(plan);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(plan);
    }

    // Delete GET
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete([FromBody] DeleteDto data)
    {
        var feature = await _context.PricingFeatures.FindAsync(data.Id);
        if (feature == null) return Json(new { success = false, error = "Feature tapılmadı" });

        _context.PricingFeatures.Remove(feature);
        await _context.SaveChangesAsync();
        return Json(new { success = true });
    }

    public class DeleteDto { public int Id { get; set; } }

    // Delete POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var plan = await _context.PricingPlans
            .Include(p => p.Features)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (plan != null)
        {
            _context.PricingPlans.Remove(plan);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // Add feature via AJAX
    [HttpPost]
    public async Task<JsonResult> AddFeature([FromBody] PricingFeature feature)
    {
        try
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

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, error = ex.Message });
        }
    }

}
