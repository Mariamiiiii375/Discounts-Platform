namespace Discounts.MVC.Models;

public class UserListItemViewModel
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public bool IsBlocked { get; set; }
    public string Role { get; set; } = string.Empty;
}
