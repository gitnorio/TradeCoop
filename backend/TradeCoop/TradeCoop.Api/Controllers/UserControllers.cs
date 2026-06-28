using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeCoop.Api.DTOs.User;
using TradeCoop.Api.DTOs.Common;
using TradeCoop.Api.Services;

namespace TradeCoop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;
    private readonly JwtService _jwtService;

    public UserController(UserService userService, JwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        try
        {
            var user = await _userService.CreateUserAsync(dto.Username, dto.Email, dto.Password);
            
            var token = _jwtService.GenerateToken(user);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "User created successfully",
                Data = new
                {
                    token = token,
                    user = new UserProfileDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        JoinedDate = user.JoinedDate,
                        IsActive = user.IsActive,
                        TotalSignals = 0,
                        WinRate = 0
                    }
                }
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ResponseDto
            {
                Success = false,
                Message = "Validation error",
                Errors = new List<string> { ex.Message }
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = "Internal server error"
            });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try
        {
            var user = await _userService.GetUserByEmailAsync(dto.Email);
            
            if (user == null || user.Password != dto.Password)
            {
                return Unauthorized(new ResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Errors = new List<string> { "Invalid credentials" }
                });
            }
            
            var token = _jwtService.GenerateToken(user);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Login successful",
                Data = new
                {
                    token = token,
                    user = new UserProfileDto
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Email = user.Email,
                        JoinedDate = user.JoinedDate,
                        IsActive = user.IsActive,
                        TotalSignals = 0,
                        WinRate = 0
                    }
                }
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = "Internal server error"
            });
        }
    }
    
    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> GetMyProfile()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ResponseDto
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var user = await _userService.GetUserByIdAsync(userId);
        
            if (user == null)
            {
                return NotFound(new ResponseDto
                {
                    Success = false,
                    Message = "User not found"
                });
            }
        
            // Calculer les statistiques réelles
            var (totalSignals, winRate) = await _userService.GetUserStatsAsync(userId);
        
            var userProfile = new UserProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                JoinedDate = user.JoinedDate,
                IsActive = user.IsActive,
                TotalSignals = totalSignals,
                WinRate = winRate
            };

            return Ok(new ResponseDto<UserProfileDto>
            {
                Success = true,
                Message = "Profile retrieved successfully",
                Data = userProfile
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = "Internal server error"
            });
        }
    }

    [Authorize]
    [HttpGet("profile/{id}")]
    public async Task<IActionResult> GetPublicProfile(string id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
        
            if (user == null)
            {
                return NotFound(new ResponseDto
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            // Calculer les statistiques
            var (totalSignals, winRate) = await _userService.GetUserStatsAsync(id);

            var publicProfile = new PublicProfileDto
            {
                Id = user.Id,
                Username = user.Username,
                JoinedDate = user.JoinedDate,
                TotalSignals = totalSignals,
                WinRate = winRate
            };

            return Ok(new ResponseDto<PublicProfileDto>
            {
                Success = true,
                Message = "Public profile retrieved successfully",
                Data = publicProfile
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = "Internal server error"
            });
        }
    }
}