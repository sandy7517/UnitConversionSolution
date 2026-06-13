using UnitConversion.Core.Entities;

namespace UnitConversion.Core.Interfaces;

/// <summary>
/// Defines the contract for the unit conversion service.
/// </summary>
public interface IConversionService
{
    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <param name="request">The conversion request.</param>
    /// <returns>The conversion result.</returns>
    Task<ConversionResult> ConvertAsync(ConversionRequest request);

    /// <summary>
    /// Gets all supported units grouped by category.
    /// </summary>
    /// <returns>A dictionary of supported units by category.</returns>
    Task<Dictionary<string, List<string>>> GetSupportedUnitsAsync();
}
