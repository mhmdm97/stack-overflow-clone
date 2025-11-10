using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackOverflowClone.API.Helpers;
using StackOverflowClone.Application.DTOs;
using StackOverflowClone.Core.Entities;
using StackOverflowClone.Core.Interfaces;
using System.Security.Claims;

namespace StackOverflowClone.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private readonly JwtTokenHelper _jwtHelper;

    public AuthController(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
        _jwtHelper = new JwtTokenHelper(configuration);
    }

    // GET: api/auth/me - Get current authenticated user
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetCurrentUser()
    {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value
                       ?? User.FindFirst("email")?.Value
                       ?? User.FindFirst("preferred_username")?.Value;

        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized(new { message = "User email not found in token" });
        }

        var user = await _unitOfWork.Users.GetByEmailAsync(userEmail);

        if (user == null)
        {
            // Auto-create user if authenticated but not in database
            var displayName = User.FindFirst(ClaimTypes.Name)?.Value
                            ?? User.FindFirst("name")?.Value
                            ?? userEmail.Split('@')[0];

            user = new User
            {
                Id = Guid.NewGuid(),
                Email = userEmail,
                DisplayName = displayName,
                Reputation = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        return Ok(user.ToDto());
    }

    // POST: api/auth/mock-login - Development only: Mock login
    [HttpPost("mock-login")]
    public async Task<ActionResult<object>> MockLogin([FromBody] MockLoginRequest request)
    {
        // Only allow in development mode with mock auth enabled
        var useMockAuth = _configuration.GetValue<bool>("Development:UseMockAuth");
        if (!useMockAuth)
        {
            return BadRequest(new { message = "Mock authentication is disabled. Please use Azure AD authentication." });
        }

        // Find or create user
        var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
        if (user == null)
        {
            user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                DisplayName = request.DisplayName ?? request.Email.Split('@')[0],
                Reputation = 0,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        // Generate JWT token
        var token = _jwtHelper.GenerateToken(user.Email, user.DisplayName, user.Id);

        return Ok(new
        {
            token,
            user = user.ToDto(),
            expiresIn = _configuration.GetValue<int>("Jwt:ExpirationMinutes") * 60 // seconds
        });
    }
}

public class MockLoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
}
