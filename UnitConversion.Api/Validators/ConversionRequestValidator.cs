using FluentValidation;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;

namespace UnitConversion.Api.Validators;

/// <summary>
/// Validator for conversion requests using FluentValidation.
/// Ensures all required fields are present and valid.
/// </summary>
public class ConversionRequestValidator : AbstractValidator<ConversionRequest>
{
    public ConversionRequestValidator()
    {
        RuleFor(x => x.Value)
            .NotNull()
            .WithMessage("Value is required.")
            .Must(v => !double.IsNaN(v) && !double.IsInfinity(v))
            .WithMessage("Value must be a valid number.");

        RuleFor(x => x.SourceUnit)
            .NotEmpty()
            .WithMessage("Source unit is required.")
            .Must(BeAValidUnit)
            .WithMessage("Source unit must be a valid unit name (e.g., Meter, Celsius, Kilogram).");

        RuleFor(x => x.TargetUnit)
            .NotEmpty()
            .WithMessage("Target unit is required.")
            .Must(BeAValidUnit)
            .WithMessage("Target unit must be a valid unit name (e.g., Meter, Celsius, Kilogram).");
    }

    private bool BeAValidUnit(string unit)
    {
        if (string.IsNullOrWhiteSpace(unit))
            return false;

        return Enum.TryParse<LengthUnit>(unit, true, out _) ||
               Enum.TryParse<TemperatureUnit>(unit, true, out _) ||
               Enum.TryParse<WeightUnit>(unit, true, out _);
    }
}
