using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using MovieFinalProject.DataAccessLayer.Entities;

namespace MovieFinalProject.DataContext.Entities;

public class AppUser : IdentityUser
{
    [NotMapped]
    public IFormFile? ProfilPhoto { get; set; }
    public string? ProfilPhotoUrl { get; set; }
    public int? RoleId { get; set; }
    public Role? Role { get; set; } 
    public string ? FullName { get; set; }
    public int WarningCount { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }
    public bool IsBanned { get; set; }
    public DateTime BanEndDate { get; set; }
    public int? SubscriptionId { get; set; }
    [ForeignKey("SubscriptionId")]
    public PricingPlan? Subscription { get; set; }
    public List<WishList> Favorites { get; set; } = new List<WishList>();
    public bool IsSubscribed { get; set; }
    public DateTime SubscriptionEndDate { get; set; }
}
