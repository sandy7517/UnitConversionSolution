using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Strategies;

/// <summary>
/// Strategy for converting between weight/mass units.
/// Uses a base unit (Kilogram) approach for all conversions.
/// </summary>
public class WeightConversionStrategy : IConversionStrategy
{
    public string UnitType => nameof(Core.Enums.UnitType.Weight);

    private static readonly Dictionary<WeightUnit, double> _toKilogramConversionFactors = new()
    {
        { WeightUnit.Kilogram, 1.0 },
        { WeightUnit.Pound, 0.45359237 },
        { WeightUnit.Ounce, 0.028349523125 }
    };

    public bool CanConvert(string sourceUnit, string targetUnit)
    {
        return Enum.TryParse<WeightUnit>(sourceUnit, true, out _) &&
               Enum.TryParse<WeightUnit>(targetUnit, true, out _);
    }

    public ConversionResult Convert(ConversionRequest request)
    {
        if (!Enum.TryParse<WeightUnit>(request.SourceUnit, true, out var sourceUnit))
        {
            throw new InvalidConversionInputException($"Invalid source weight unit: {request.SourceUnit}");
        }

        if (!Enum.TryParse<WeightUnit>(request.TargetUnit, true, out var targetUnit))
        {
            throw new InvalidConversionInputException($"Invalid target weight unit: {request.TargetUnit}");
        }

        var valueInKilograms = request.Value * _toKilogramConversionFactors[sourceUnit];
        var convertedValue = valueInKilograms / _toKilogramConversionFactors[targetUnit];

        return new ConversionResult
        {
            SourceValue = request.Value,
            SourceUnit = sourceUnit.ToString(),
            TargetValue = Math.Round(convertedValue, 6),
            TargetUnit = targetUnit.ToString(),
            FormattedResult = $"{request.Value} {sourceUnit} = {Math.Round(convertedValue, 6)} {targetUnit}"
        };
    }
}
