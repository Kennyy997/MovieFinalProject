public class ProfileSettingsViewModel
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Name { get; set; } = null!;
    public IFormFile? Avatar { get; set; }
}
