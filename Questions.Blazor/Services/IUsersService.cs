using Questions.Blazor.ViewModels;
using System.Threading.Tasks;
using Questions.Blazor.DTOs;

namespace Questions.Blazor.Services;

public interface IUsersService
{
    public Task<LoginResponseDto?> LoginAsync(LoginViewModel model);
    public Task LogoutAsync(string userId);
}