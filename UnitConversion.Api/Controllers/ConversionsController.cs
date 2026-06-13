using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionsController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly IValidator<ConversionRequest> _validator;
    private readonly ILogger<ConversionsController> _logger;

    public ConversionsController(
        IConversionService conversionService,
        IValidator<ConversionRequest> validator,
        ILogger<ConversionsController> logger)
    {
        _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [HttpPost]
    public async Task<ActionResult<ConversionResult>> ConvertUnit([FromBody] ConversionRequest request)
    {
        _logger.LogInformation(
            "Conversion request received: {Value} {SourceUnit} to {TargetUnit}",
            request.Value,
            request.SourceUnit,
            request.TargetUnit);

        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Validation failed for conversion request: {Errors}",
                string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));

            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = "One or more validation errors occurred.",
                Instance = HttpContext.Request.Path,
                Extensions =
                {
                    ["errors"] = validationResult.Errors.Select(e => new
                    {
                        property = e.PropertyName,
                        error = e.ErrorMessage
                    }).ToList()
                }
            });
        }

        var result = await _conversionService.ConvertAsync(request);

        _logger.LogInformation(
            "Conversion successful: {SourceValue} {SourceUnit} = {TargetValue} {TargetUnit}",
            result.SourceValue,
            result.SourceUnit,
            result.TargetValue,
            result.TargetUnit);

        return Ok(result);
    }
    [HttpGet("supported-units")]
    public async Task<ActionResult<Dictionary<string, List<string>>>> GetSupportedUnits()
    {
        var supportedUnits = await _conversionService.GetSupportedUnitsAsync();
        return Ok(supportedUnits);
    }

    [HttpGet("health")]
    public ActionResult GetHealth()
    {
        return Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }
}
