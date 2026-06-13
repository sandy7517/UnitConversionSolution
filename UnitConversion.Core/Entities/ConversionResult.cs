namespace UnitConversion.Core.Entities;

/// <summary>
/// Represents the result of a unit conversion.
/// </summary>
public class ConversionResult
{
    /// <summary>
    /// The original value that was converted.
    /// </summary>
    public double SourceValue { get; set; }

    /// <summary>
    /// The source unit.
    /// </summary>
    public string SourceUnit { get; set; } = string.Empty;

    /// <summary>
    /// The converted value.
    /// </summary>
    public double TargetValue { get; set; }

    /// <summary>
    /// The target unit.
    /// </summary>
    public string TargetUnit { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable representation of the conversion.
    /// </summary>
    public string FormattedResult { get; set; } = string.Empty;
}
