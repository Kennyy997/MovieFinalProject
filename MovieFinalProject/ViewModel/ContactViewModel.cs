using System.ComponentModel.DataAnnotations;

namespace MovieFinalProject.ViewModel
{
    public class ContactViewModel
    {

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        
        public required string Message { get; set; }
    }
}
