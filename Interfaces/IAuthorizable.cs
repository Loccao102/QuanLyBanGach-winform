using BanGachApp.Models.Users;

namespace BanGachApp.Interfaces;

public interface IAuthorizable
{
    /// <summary>
    /// Determines if the given role is authorized to access this component.
    /// </summary>
    /// <param name="role">The current user's role.</param>
    /// <returns>True if authorized, otherwise false.</returns>
    bool IsAuthorized(UserRole role);
}
