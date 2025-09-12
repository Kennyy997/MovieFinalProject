using MovieFinalProject.DataContext.Entities;

public class Subscription : BaseEntity
{
    public string UserId { get; set; } = null!;
    public AppUser User { get; set; } = null!;

    public int PricingPlanId { get; set; }
    public PricingPlan PricingPlan { get; set; } = null!;

    public string PaymentMethod { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
}
