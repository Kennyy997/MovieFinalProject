using System.ComponentModel.DataAnnotations;

namespace MovieFinalProject.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        public string Email { get; set; } = null!;
    }
}
