namespace UnitConversion.Core.Exceptions;

/// <summary>
/// Exception thrown when invalid input is provided for conversion.
/// </summary>
public class InvalidConversionInputException : Exception
{
    public InvalidConversionInputException(string message) : base(message)
    {
    }

    public InvalidConversionInputException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
