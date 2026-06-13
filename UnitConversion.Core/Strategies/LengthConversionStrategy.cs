using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Strategies;

/// <summary>
/// Strategy for converting between length units.
/// Uses a base unit (Meter) approach for all conversions.
/// </summary>
public class LengthConversionStrategy : IConversionStrategy
{
    public string UnitType => nameof(Core.Enums.UnitType.Length);

    private static readonly Dictionary<LengthUnit, double> _toMeterConversionFactors = new()
    {
        { LengthUnit.Meter, 1.0 },
        { LengthUnit.Kilometer, 1000.0 },
        { LengthUnit.Foot, 0.3048 },
        { LengthUnit.Inch, 0.0254 }
    };

    public bool CanConvert(string sourceUnit, string targetUnit)
    {
        return Enum.TryParse<LengthUnit>(sourceUnit, true, out _) &&
               Enum.TryParse<LengthUnit>(targetUnit, true, out _);
    }

    public ConversionResult Convert(ConversionRequest request)
    {
        if (!Enum.TryParse<LengthUnit>(request.SourceUnit, true, out var sourceUnit))
        {
            throw new InvalidConversionInputException($"Invalid source length unit: {request.SourceUnit}");
        }

        if (!Enum.TryParse<LengthUnit>(request.TargetUnit, true, out var targetUnit))
        {
            throw new InvalidConversionInputException($"Invalid target length unit: {request.TargetUnit}");
        }

        var valueInMeters = request.Value * _toMeterConversionFactors[sourceUnit];
        var convertedValue = valueInMeters / _toMeterConversionFactors[targetUnit];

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
