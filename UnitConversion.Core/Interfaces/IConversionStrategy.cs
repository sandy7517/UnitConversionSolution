using UnitConversion.Core.Entities;

namespace UnitConversion.Core.Interfaces;

/// <summary>
/// Defines the contract for a unit conversion strategy.
/// Each implementation handles conversions for a specific unit type (e.g., Length, Temperature, Weight).
/// </summary>
public interface IConversionStrategy
{
    /// <summary>
    /// Gets the type of units this strategy can handle.
    /// </summary>
    string UnitType { get; }

    /// <summary>
    /// Determines whether this strategy can handle the conversion between the specified units.
    /// </summary>
    /// <param name="sourceUnit">The source unit name.</param>
    /// <param name="targetUnit">The target unit name.</param>
    /// <returns>True if the strategy can handle the conversion; otherwise, false.</returns>
    bool CanConvert(string sourceUnit, string targetUnit);

    /// <summary>
    /// Performs the conversion from the source unit to the target unit.
    /// </summary>
    /// <param name="request">The conversion request containing value, source, and target units.</param>
    /// <returns>The conversion result.</returns>
    ConversionResult Convert(ConversionRequest request);
}
