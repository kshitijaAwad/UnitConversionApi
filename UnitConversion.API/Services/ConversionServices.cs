using UnitConversion.API.Constants;

namespace UnitConversion.API.Services;

public class ConversionService : IConversionService
{
    public double Convert(
        string category,
        string fromUnit,
        string toUnit,
        double value)
    {
        category = category.ToLower();

        return category switch
        {
            "length" => ConvertByFactor(
                LengthUnits.Factors,
                fromUnit,
                toUnit,
                value),

            "weight" => ConvertByFactor(
                WeightUnits.Factors,
                fromUnit,
                toUnit,
                value),

            "temperature" => ConvertTemperature(
                fromUnit,
                toUnit,
                value),

            _ => throw new ArgumentException("Invalid category")
        };
    }

    private double ConvertByFactor(
        Dictionary<string, double> units,
        string from,
        string to,
        double value)
    {
        from = from.ToLower();
        to = to.ToLower();

        if (!units.ContainsKey(from))
            throw new ArgumentException($"Invalid unit: {from}");

        if (!units.ContainsKey(to))
            throw new ArgumentException($"Invalid unit: {to}");

        double baseValue = value * units[from];

        return baseValue / units[to];
    }

    private double ConvertTemperature(
        string from,
        string to,
        double value)
    {
        from = from.ToLower();
        to = to.ToLower();

        double celsius = from switch
        {
            "celsius" => value,
            "fahrenheit" => (value - 32) * 5 / 9,
            "kelvin" => value - 273.15,
            _ => throw new ArgumentException("Invalid temperature unit")
        };

        return to switch
        {
            "celsius" => celsius,
            "fahrenheit" => celsius * 9 / 5 + 32,
            "kelvin" => celsius + 273.15,
            _ => throw new ArgumentException("Invalid temperature unit")
        };
    }
}