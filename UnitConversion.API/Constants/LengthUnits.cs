namespace UnitConversion.API.Constants;

public static class LengthUnits
{
	public static readonly Dictionary<string, double> Factors =
		new()
		{
			{ "meter", 1 },
			{ "kilometer", 1000 },
			{ "foot", 0.3048 },
			{ "inch", 0.0254 }
		};
}