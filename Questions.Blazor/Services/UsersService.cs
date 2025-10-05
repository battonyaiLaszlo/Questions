using System.Net.Http.Json;
using Questions.Blazor.DTOs;
using Questions.Blazor.ViewModels;

namespace Questions.Blazor.Services;

public class UsersService : IUsersService
{
    private readonly HttpClient _httpClient;

    public UsersService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<LoginResponseDto?> LoginAsync(LoginViewModel model)
    {
        var response = await _httpClient.PostAsJsonAsync("api/user/login", model);
        
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<LoginResponseDto>();

        return null;
    }

    public async Task LogoutAsync(string userId)
    {
        var response = await _httpClient.PostAsJsonAsync("api/user/logout-b", userId);
    }
}