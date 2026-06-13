using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Factories;

/// <summary>
/// Factory for creating and managing conversion strategies.
/// Uses the Strategy Pattern to dynamically select the appropriate conversion implementation.
/// This design allows for easy extension - new unit types can be added by registering new strategies
/// without modifying existing code (Open/Closed Principle).
/// </summary>
public class ConversionStrategyFactory : IConversionStrategyFactory
{
    private readonly IEnumerable<IConversionStrategy> _strategies;

    public ConversionStrategyFactory(IEnumerable<IConversionStrategy> strategies)
    {
        _strategies = strategies ?? throw new ArgumentNullException(nameof(strategies));
    }

    public IConversionStrategy GetStrategy(string sourceUnit, string targetUnit)
    {
        if (string.IsNullOrWhiteSpace(sourceUnit))
        {
            throw new InvalidConversionInputException("Source unit cannot be null or empty.");
        }

        if (string.IsNullOrWhiteSpace(targetUnit))
        {
            throw new InvalidConversionInputException("Target unit cannot be null or empty.");
        }

        var strategy = _strategies.FirstOrDefault(s => s.CanConvert(sourceUnit, targetUnit));

        if (strategy == null)
        {
            throw new UnsupportedConversionException(
                sourceUnit,
                targetUnit,
                $"No conversion strategy found for converting from '{sourceUnit}' to '{targetUnit}'. " +
                "Please ensure both units are valid and belong to the same category.");
        }

        return strategy;
    }
}
