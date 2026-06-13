namespace UnitConversion.Core.Entities;

public class ConversionRequest
{
    public double Value { get; set; }
    public string SourceUnit { get; set; } = string.Empty;
    public string TargetUnit { get; set; } = string.Empty;
}
