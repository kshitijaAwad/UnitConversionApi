using UnitConversion.API.Services;

namespace UnitConversion.Tests;

public class ConversionTests
{
    [Fact]
    public void MeterToFoot_ShouldConvert()
    {
        var service = new ConversionService();

        var result = service.Convert(
            "length",
            "meter",
            "foot",
            1);

        Assert.Equal(3.28084, result, 5);
    }

    [Fact]
    public void KilogramToPound_ShouldConvert()
    {
        var service = new ConversionService();

        var result = service.Convert(
            "weight",
            "kilogram",
            "pound",
            1);

        Assert.Equal(2.20462, result, 5);
    }

    [Fact]
    public void CelsiusToFahrenheit_ShouldConvert()
    {
        var service = new ConversionService();

        var result = service.Convert(
            "temperature",
            "celsius",
            "fahrenheit",
            100);

        Assert.Equal(212, result);
    }
}