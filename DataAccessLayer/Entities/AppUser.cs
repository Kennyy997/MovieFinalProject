using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using MovieFinalProject.Data;
using MovieFinalProject.DataAccessLayer.Entities;

namespace MovieFinalProject.DataContext.Entities;

public class AppUser : IdentityUser
{
    [NotMapped]
    public IFormFile? ProfilPhoto { get; set; }

    public string? ProfilPhotoUrl { get; set; }
    public int? RoleId { get; set; }
    public string? FullName { get; set; }
    public int WarningCount { get; set; } = 0;
    public DateTime? LockedUntil { get; set; }
    public bool IsBanned { get; set; }
    public DateTime BanEndDate { get; set; }
    public int? SubscriptionId { get; set; }

    [ForeignKey("SubscriptionId")]
    public PricingPlan? Subscription { get; set; }

    [DataType(DataType.Password)]
    public string? OldPassword { get; set; }

    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
    public string? ConfirmPassword { get; set; }
    public int FilmsWatched { get; set; } = 0;
    public int CommentsCount { get; set; } = 0;
    public int ReviewsCount { get; set; } = 0;

     public string? CurrentPlanName { get; set; }  
     public DateTime? PlanExpiryDate { get; set; } 

    public int? CurrentPlanId { get; set; }
    public PricingPlan? CurrentPlan { get; set; }
    public List<WishList> Favorites { get; set; } = new List<WishList>();
    public bool IsSubscribed { get; set; }
    public DateTime SubscriptionEndDate { get; set; }
    [NotMapped]
    public decimal CurrentPlanPrice => IsSubscribed && Subscription != null ? Subscription.Price : 0m;
}
