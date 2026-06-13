namespace UnitConversion.API.Constants;

public static class WeightUnits
{
    public static readonly Dictionary<string, double> Factors =
        new()
        {
            { "kilogram", 1 },
            { "gram", 0.001 },
            { "pound", 0.45359237 }
        };
}