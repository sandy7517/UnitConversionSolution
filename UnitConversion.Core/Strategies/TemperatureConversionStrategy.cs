using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Strategies;

/// <summary>
/// Strategy for converting between temperature units.
/// Uses proper formulas for temperature conversion (not simple multiplication).
/// </summary>
public class TemperatureConversionStrategy : IConversionStrategy
{
    public string UnitType => nameof(Core.Enums.UnitType.Temperature);

    public bool CanConvert(string sourceUnit, string targetUnit)
    {
        return Enum.TryParse<TemperatureUnit>(sourceUnit, true, out _) &&
               Enum.TryParse<TemperatureUnit>(targetUnit, true, out _);
    }

    public ConversionResult Convert(ConversionRequest request)
    {
        if (!Enum.TryParse<TemperatureUnit>(request.SourceUnit, true, out var sourceUnit))
        {
            throw new InvalidConversionInputException($"Invalid source temperature unit: {request.SourceUnit}");
        }

        if (!Enum.TryParse<TemperatureUnit>(request.TargetUnit, true, out var targetUnit))
        {
            throw new InvalidConversionInputException($"Invalid target temperature unit: {request.TargetUnit}");
        }

        var celsius = ConvertToCelsius(request.Value, sourceUnit);
        var convertedValue = ConvertFromCelsius(celsius, targetUnit);

        return new ConversionResult
        {
            SourceValue = request.Value,
            SourceUnit = sourceUnit.ToString(),
            TargetValue = Math.Round(convertedValue, 6),
            TargetUnit = targetUnit.ToString(),
            FormattedResult = $"{request.Value} {sourceUnit} = {Math.Round(convertedValue, 6)} {targetUnit}"
        };
    }

    private static double ConvertToCelsius(double value, TemperatureUnit sourceUnit)
    {
        return sourceUnit switch
        {
            TemperatureUnit.Celsius => value,
            TemperatureUnit.Fahrenheit => (value - 32) * 5 / 9,
            TemperatureUnit.Kelvin => value - 273.15,
            _ => throw new InvalidConversionInputException($"Unknown temperature unit: {sourceUnit}")
        };
    }

    private static double ConvertFromCelsius(double celsius, TemperatureUnit targetUnit)
    {
        return targetUnit switch
        {
            TemperatureUnit.Celsius => celsius,
            TemperatureUnit.Fahrenheit => celsius * 9 / 5 + 32,
            TemperatureUnit.Kelvin => celsius + 273.15,
            _ => throw new InvalidConversionInputException($"Unknown temperature unit: {targetUnit}")
        };
    }
}
