namespace Discounts.Domain.Common.Contracts;

public interface ICurrentUserContext
{
    Guid? UserId { get; }
    string? UserRole { get; }
    bool IsInRole(string roleName);
}