namespace UnitConversion.API.Services;

public interface IConversionService
{
    double Convert(
        string category,
        string fromUnit,
        string toUnit,
        double value);
}