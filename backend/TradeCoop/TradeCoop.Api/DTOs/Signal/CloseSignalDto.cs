namespace TradeCoop.Api.DTOs.Signal;

public class CloseSignalDto
{
    public string ActualClosePrice { get; set; } = string.Empty;
    public bool IsSuccessful { get; set; }
}