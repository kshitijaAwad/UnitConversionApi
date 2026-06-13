namespace UnitConversion.API.Models;

public class ConversionResponseDto
{
    public string Category { get; set; } = string.Empty;

    public string FromUnit { get; set; } = string.Empty;

    public string ToUnit { get; set; } = string.Empty;

    public double InputValue { get; set; }

    public double ConvertedValue { get; set; }
}