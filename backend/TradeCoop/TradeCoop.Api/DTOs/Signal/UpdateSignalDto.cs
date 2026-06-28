using TradeCoop.Api.Enums;

namespace TradeCoop.Api.DTOs.Signal;

public class UpdateSignalDto
{
    public SignalStatus Status { get; set; }
    public string? ActualClosePrice { get; set; }
    public bool? IsSuccessful { get; set; }
}