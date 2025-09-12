using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MovieFinalProject.Areas.Admin.Models
{
    public class UserCreateViewModel
    {
        public required string Username { get; set; }
        public required string FullName { get; set; }
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        [DataType(DataType.Password)]
        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long.")]
        public required string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public required string ConfirmPassword { get; set; }
        public List<SelectListItem>? Roles { get; set; } = new List<SelectListItem>();
        public string? SelectedRole { get; set; } 
    }


    public class UserViewModel
    {
        public required string Id { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class UserEditViewModel
    {
        public required string Id { get; set; }
        public required string UserName { get; set; }
        public required string Email { get; set; }
        public List<SelectListItem>? Roles { get; set; } = new List<SelectListItem>();
        public string? SelectedRole { get; set; }
    }

}
