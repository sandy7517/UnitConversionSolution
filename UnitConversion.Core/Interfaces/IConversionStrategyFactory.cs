using UnitConversion.Core.Entities;

namespace UnitConversion.Core.Interfaces;

/// <summary>
/// Factory for creating and managing conversion strategies.
/// </summary>
public interface IConversionStrategyFactory
{
    /// <summary>
    /// Gets the appropriate conversion strategy based on the source and target units.
    /// </summary>
    /// <param name="sourceUnit">The source unit name.</param>
    /// <param name="targetUnit">The target unit name.</param>
    /// <returns>The conversion strategy that can handle the specified units.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no strategy is found for the units.</exception>
    IConversionStrategy GetStrategy(string sourceUnit, string targetUnit);
}
