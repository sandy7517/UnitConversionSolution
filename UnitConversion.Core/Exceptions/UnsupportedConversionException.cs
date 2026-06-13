namespace UnitConversion.Core.Exceptions;

/// <summary>
/// Exception thrown when an unsupported unit conversion is requested.
/// </summary>
public class UnsupportedConversionException : Exception
{
    public string SourceUnit { get; }
    public string TargetUnit { get; }

    public UnsupportedConversionException(string sourceUnit, string targetUnit)
        : base($"Conversion from '{sourceUnit}' to '{targetUnit}' is not supported.")
    {
        SourceUnit = sourceUnit;
        TargetUnit = targetUnit;
    }

    public UnsupportedConversionException(string sourceUnit, string targetUnit, string message)
        : base(message)
    {
        SourceUnit = sourceUnit;
        TargetUnit = targetUnit;
    }
}
