using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TradeCoop.Api.DTOs.Signal;
using TradeCoop.Api.DTOs.Common;
using TradeCoop.Api.Services;
using TradeCoop.Api.Enums;

namespace TradeCoop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SignalController : ControllerBase
{
    private readonly SignalService _signalService;

    public SignalController(SignalService signalService)
    {
        _signalService = signalService;
    }
    
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateSignal([FromBody] CreateSignalDto dto)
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
            
            var signal = await _signalService.CreateSignalAsync(
                userId, dto.Symbol, dto.Type, dto.EntryPrice, dto.TakeProfit, dto.StopLoss);

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Signal created successfully",
                Data = new
                {
                    signalId = signal.Id,
                    symbol = signal.Symbol.ToString(),
                    type = signal.Type.ToString(),
                    entryPrice = signal.EntryPrice,
                    takeProfit = signal.TakeProfit,
                    stopLoss = signal.StopLoss,
                    status = signal.Status.ToString(),
                    createdAt = signal.CreatedAt,
                }
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ResponseDto
            {
                Success = false,
                Message = "Invalid data",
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


    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAllSignals()
    {
        try
        {
            var signals = await _signalService.GetAllSignalsAsync();
            
            var result = signals.Select(s => new {
                id = s.Id,
                symbol = s.Symbol.ToString(),
                type = s.Type.ToString(),
                entryPrice = s.EntryPrice,
                takeProfit = s.TakeProfit,
                stopLoss = s.StopLoss,
                status = s.Status.ToString(),
                createdAt = s.CreatedAt,
                activatedAt = s.ActivatedAt,
                closedAt = s.ClosedAt,
                isSuccessful = s.IsSuccessful,
                user = new {
                    id = s.User.Id,
                    username = s.User.Username
                }
            });

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Signals retrieved successfully",
                Data = result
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
    
    [AllowAnonymous]
    [HttpGet("symbol/{symbol}")]
    public async Task<IActionResult> GetSignalsBySymbol(Symbol symbol)
    {
        try
        {
            var signals = await _signalService.GetSignalsBySymbolAsync(symbol);
        
            var result = signals.Select(s => new {
                id = s.Id,
                symbol = s.Symbol.ToString(),
                type = s.Type.ToString(),
                entryPrice = s.EntryPrice,
                takeProfit = s.TakeProfit,
                stopLoss = s.StopLoss,
                status = s.Status.ToString(),
                createdAt = s.CreatedAt,
                isSuccessful = s.IsSuccessful,
                user = new {
                    id = s.User.Id,
                    username = s.User.Username
                }
            });

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = $"Signals for {symbol} retrieved successfully",
                Data = result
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
    
    // Obtenir signaux PENDING d'un symbole
    [AllowAnonymous]
    [HttpGet("symbol/{symbol}/pending")]
    public async Task<IActionResult> GetPendingSignalsBySymbol(Symbol symbol)
    {
        try
        {
            var signals = await _signalService.GetSignalsBySymbolAndStatusAsync(symbol, SignalStatus.PENDING);
        
            var result = signals.Select(s => new {
                id = s.Id,
                symbol = s.Symbol.ToString(),
                type = s.Type.ToString(),
                entryPrice = s.EntryPrice,
                takeProfit = s.TakeProfit,
                stopLoss = s.StopLoss,
                status = s.Status.ToString(),
                createdAt = s.CreatedAt,
                user = new {
                    id = s.User.Id,
                    username = s.User.Username
                }
            });

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = $"Pending signals for {symbol} retrieved successfully",
                Data = result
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
    
    [AllowAnonymous]
    [HttpGet("symbol/{symbol}/active")]
    public async Task<IActionResult> GetActiveSignalsBySymbol(Symbol symbol)
    {
        try
        {
            var signals = await _signalService.GetActiveSignalsBySymbolAsync(symbol);
        
            var result = signals.Select(s => new {
                id = s.Id,
                symbol = s.Symbol.ToString(),
                type = s.Type.ToString(),
                entryPrice = s.EntryPrice,
                takeProfit = s.TakeProfit,
                stopLoss = s.StopLoss,
                status = s.Status.ToString(),
                createdAt = s.CreatedAt,
                user = new {
                    id = s.User.Id,
                    username = s.User.Username
                }
            });

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = $"Active signals for {symbol} retrieved successfully",
                Data = result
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
    [HttpGet("user/me")]
    public async Task<IActionResult> GetMySignals()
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
        
            var signals = await _signalService.GetSignalsByUserAsync(userId);
        
            var result = signals.Select(s => new {
                id = s.Id,
                symbol = s.Symbol.ToString(),
                type = s.Type.ToString(),
                entryPrice = s.EntryPrice,
                takeProfit = s.TakeProfit,
                stopLoss = s.StopLoss,
                status = s.Status.ToString(),
                createdAt = s.CreatedAt,
                isSuccessful = s.IsSuccessful
            });

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Your signals retrieved successfully",
                Data = result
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
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetSignalsByUser(string userId)
    {
        try
        {
            var signals = await _signalService.GetSignalsByUserAsync(userId);
            
            var result = signals.Select(s => new {
                id = s.Id,
                symbol = s.Symbol.ToString(),
                type = s.Type.ToString(),
                entryPrice = s.EntryPrice,
                takeProfit = s.TakeProfit,
                stopLoss = s.StopLoss,
                status = s.Status.ToString(),
                createdAt = s.CreatedAt,
                isSuccessful = s.IsSuccessful
            });

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "User signals retrieved successfully",
                Data = result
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
    
    [AllowAnonymous]
    [HttpGet("{signalId}")]
    public async Task<IActionResult> GetSignalById(string signalId)
    {
        try
        {
            var signal = await _signalService.GetSignalByIdAsync(signalId);
            
            if (signal == null)
            {
                return NotFound(new ResponseDto
                {
                    Success = false,
                    Message = "Signal not found"
                });
            }

            return Ok(new ResponseDto<object>
            {
                Success = true,
                Message = "Signal retrieved successfully",
                Data = new
                {
                    id = signal.Id,
                    symbol = signal.Symbol.ToString(),
                    type = signal.Type.ToString(),
                    entryPrice = signal.EntryPrice,
                    takeProfit = signal.TakeProfit,
                    stopLoss = signal.StopLoss,
                    status = signal.Status.ToString(),
                    createdAt = signal.CreatedAt,
                    isSuccessful = signal.IsSuccessful,
                    user = new
                    {
                        id = signal.User.Id,
                        username = signal.User.Username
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
}