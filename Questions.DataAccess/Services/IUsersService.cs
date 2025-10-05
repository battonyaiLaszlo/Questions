using Questions.DataAccess.Models;

namespace Questions.DataAccess.Services;

public interface IUsersService
{
    Task AddUserAsync(User user, string password);
    Task<User> LoginAsync(string email, string password, bool fromAdminPortal = false);
    Task LogoutAsync(string? id);
    Task<User?> GetCurrentUserAsync();
    string? GetCurrentUserId();
    Task<User?> GetUserByIdAsync(string id);
    bool IsCurrentUserAdmin();
    Task<bool> IsUserLoggedIn(string id);
}