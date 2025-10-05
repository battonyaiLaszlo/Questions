using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Questions.DataAccess.Models;
using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Questions.DataAccess.Services;

public class UsersService : IUsersService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly RoleManager<UserRole> _roleManager;
    private readonly SignInManager<User> _signInManager;
    private readonly UserManager<User> _userManager;

    public UsersService(SignInManager<User> signInManager, UserManager<User> userManager, IHttpContextAccessor httpContextAccessor, RoleManager<UserRole> roleManager)
    {
        _userManager = userManager;
        _httpContextAccessor = httpContextAccessor;
        _roleManager = roleManager;
        _signInManager = signInManager;
    }

    public async Task AddUserAsync(User user, string password)
    {
        var userAsync = await _userManager.FindByEmailAsync(user.Email!);

        if (userAsync != null)
            throw new InvalidDataException("Az email-cím már létezik.");

        var newUserAsync = await _userManager.CreateAsync(user, password);

        if (!newUserAsync.Succeeded)
        {
            var errors = string.Join("; ", newUserAsync.Errors.Select(e => e.Description));
            throw new InvalidDataException($"Regisztrációs hiba: {errors}");
        }
        
        await _userManager.AddToRoleAsync(user, Role.Felhasznalo.ToString());
    }

    public async Task<User> LoginAsync(string email, string password, bool fromAdminPortal = false)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) throw new AccessViolationException("Hibás felhasználónév vagy jelszó!");

        var result = await _signInManager.PasswordSignInAsync(email, password, false, false);
        if (!result.Succeeded) throw new AccessViolationException("Hibás felhasználónév vagy jelszó");

        if (fromAdminPortal)
        {
            user.IsLoggedIn = true;
            await _userManager.UpdateAsync(user);
        }
        
        return user;
    }

    public async Task LogoutAsync(string? userId = null)
    {

        if (userId != null)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsLoggedIn = false;
                await _userManager.UpdateAsync(user);
            }
        }
        await _signInManager.SignOutAsync();
    }

    public async Task<User?> GetCurrentUserAsync()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return null;
        
        return await _userManager.FindByIdAsync(userId);
    }

    public string? GetCurrentUserId()
    {
        var id = _httpContextAccessor.HttpContext?.User.FindFirstValue("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");
        if (id == null)
            return null;

        return id;
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return null;
        return user;
    }


    public bool IsCurrentUserAdmin()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        if (user == null) return false;

        var roles = user.Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        return roles.Contains(Role.Rendszeradmin.ToString());
    }

    public async Task<bool> IsUserLoggedIn(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        
        if (user == null) return false;

        return user.IsLoggedIn;
    }
}