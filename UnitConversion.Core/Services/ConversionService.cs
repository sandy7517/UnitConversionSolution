using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Services;

/// <summary>
/// Service for performing unit conversions.
/// Orchestrates the conversion process using the appropriate strategy from the factory.
/// </summary>
public class ConversionService : IConversionService
{
    private readonly IConversionStrategyFactory _strategyFactory;

    public ConversionService(IConversionStrategyFactory strategyFactory)
    {
        _strategyFactory = strategyFactory ?? throw new ArgumentNullException(nameof(strategyFactory));
    }

    public Task<ConversionResult> ConvertAsync(ConversionRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (double.IsNaN(request.Value) || double.IsInfinity(request.Value))
        {
            throw new InvalidConversionInputException("Value must be a valid number.");
        }

        var strategy = _strategyFactory.GetStrategy(request.SourceUnit, request.TargetUnit);
        var result = strategy.Convert(request);

        return Task.FromResult(result);
    }

    public Task<Dictionary<string, List<string>>> GetSupportedUnitsAsync()
    {
        var supportedUnits = new Dictionary<string, List<string>>
        {
            {
                "Length",
                Enum.GetNames(typeof(LengthUnit)).ToList()
            },
            {
                "Temperature",
                Enum.GetNames(typeof(TemperatureUnit)).ToList()
            },
            {
                "Weight",
                Enum.GetNames(typeof(WeightUnit)).ToList()
            }
        };

        return Task.FromResult(supportedUnits);
    }
}
