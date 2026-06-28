using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeCoop.Api.Services;
using TradeCoop.Api.DTOs.Common;

namespace TradeCoop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserStatsController : ControllerBase
{
    private readonly UserStatsService _userStatsService;

    public UserStatsController(UserStatsService userStatsService)
    {
        _userStatsService = userStatsService;
    }

    /// <summary>
    /// GET /api/userstats/current - Récupère les stats du mois actuel de l'utilisateur connecté
    /// </summary>
    [Authorize]
    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentMonthStats()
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

            var now = DateTime.UtcNow;
            
            // Calculer/mettre à jour les stats du mois actuel
            await _userStatsService.UpdateUserStatsForMonthAsync(userId, now.Year, now.Month);
            
            // Récupérer les stats
            var stats = await _userStatsService.GetCurrentMonthStatsAsync(userId);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Stats retrieved successfully",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// GET /api/userstats/history - Récupère l'historique complet des stats de l'utilisateur connecté
    /// </summary>
    [Authorize]
    [HttpGet("history")]
    public async Task<IActionResult> GetStatsHistory()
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

            var stats = await _userStatsService.GetAllUserStatsAsync(userId);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Stats history retrieved successfully",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// GET /api/userstats/overall - Récupère le winrate global (tous temps) de l'utilisateur connecté
    /// </summary>
    [Authorize]
    [HttpGet("overall")]
    public async Task<IActionResult> GetOverallWinRate()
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

            var winRate = await _userStatsService.GetOverallWinRateAsync(userId);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Overall winrate retrieved successfully",
                Data = new { winRate }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// GET /api/userstats/user/{userId}/current - Récupère les stats du mois actuel d'un utilisateur public
    /// </summary>
    [HttpGet("user/{userId}/current")]
    public async Task<IActionResult> GetUserCurrentMonthStats(string userId)
    {
        try
        {
            var stats = await _userStatsService.GetCurrentMonthStatsAsync(userId);

            if (stats == null)
            {
                return NotFound(new ResponseDto
                {
                    Success = false,
                    Message = "No stats found for this user"
                });
            }

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Stats retrieved successfully",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// GET /api/userstats/user/{userId}/history - Récupère l'historique complet d'un utilisateur public
    /// </summary>
    [HttpGet("user/{userId}/history")]
    public async Task<IActionResult> GetUserStatsHistory(string userId)
    {
        try
        {
            var stats = await _userStatsService.GetAllUserStatsAsync(userId);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Stats history retrieved successfully",
                Data = stats
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// GET /api/userstats/leaderboard - Récupère le top traders du mois actuel
    /// </summary>
    [HttpGet("leaderboard")]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int limit = 10)
    {
        try
        {
            if (limit < 1 || limit > 100)
            {
                return BadRequest(new ResponseDto
                {
                    Success = false,
                    Message = "Limit must be between 1 and 100"
                });
            }

            var topTraders = await _userStatsService.GetTopTradersCurrentMonthAsync(limit);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Leaderboard retrieved successfully",
                Data = topTraders
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseDto
            {
                Success = false,
                Message = $"Internal server error: {ex.Message}"
            });
        }
    }
}