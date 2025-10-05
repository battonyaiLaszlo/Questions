//using AutoMapper;
using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Question.Shared.DTOs;
using Questions.DataAccess.Models;
using Questions.DataAccess.Services;

namespace Questions.WebAPI.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly IUsersService _usersService;
    //private readonly IMapper _mapper;

    public UserController(IUsersService userServices /*,IMapper mapper*/)
    {
        _usersService = userServices;
        //_mapper = mapper;
    }

    /// <summary>
    /// Register
    /// </summary>
    /// <param name="registerRequestDto"></param>
    /// <response code="201">User created successfully</response>
    /// <response code="400">Bad Request</response>
    [HttpPost("register")]
    [ProducesResponseType(statusCode: StatusCodes.Status201Created, type: typeof(RegisterRequestDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
    {
        var user = new User
        {
            UserName = registerRequestDto.Email,
            Email = registerRequestDto.Email,
            Name = registerRequestDto.Name
        };
        
        try
        {
            await _usersService.AddUserAsync(user, registerRequestDto.Password);
            return Created(string.Empty, null);
        }
        catch (Exception e)
        {
            Console.WriteLine($"Regisztrációs hiba: {e}");
            return BadRequest(new { message = e.Message });
        }
    }

    /// <summary>
    /// Login
    /// </summary>
    /// <param name="loginRequestDto"></param>
    /// <response code="201">User logged in successfully</response>
    /// <response code="400">Bad Request</response>
    [ProducesResponseType(statusCode: StatusCodes.Status200OK, type: typeof(LoginResponseDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
    {
        //Console.WriteLine(loginRequestDto.Email + " " + loginRequestDto.Password);
        try
        {
            var user = await _usersService.LoginAsync(loginRequestDto.Email, loginRequestDto.Password, loginRequestDto.FromAdminPortal ?? false);
            return Ok(new LoginResponseDto()
            {
                Id = user.Id,
                Email = user.Email!,
                Name = user.Name
            });
        }
        catch (Exception e)
        {
            return BadRequest(new { message = e.Message });
        }
    }
    /// <summary>
    /// Logout
    /// </summary>
    /// <response code="201">User logged out successfully</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _usersService.LogoutAsync(null);
        return NoContent();
    }

    /// <summary>
    /// Logout from Blazor page
    /// </summary>
    /// <response code="201">User logged out successfully</response>
    /// <response code="400">Bad Request</response>
    /// <response code="401">Unauthorized</response>
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [HttpPost("logout-b")]
    public async Task<IActionResult> LogoutB([FromBody]string userId)
    {
        var user = await _usersService.GetUserByIdAsync(userId);
        
        if (user != null && user.IsLoggedIn) await _usersService.LogoutAsync(userId);
        
        return NoContent();
    }  
}