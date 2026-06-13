using System.Reflection;
using FluentValidation;
using Microsoft.OpenApi.Models;
using UnitConversion.Api.Middleware;
using UnitConversion.Api.Validators;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Factories;
using UnitConversion.Core.Interfaces;
using UnitConversion.Core.Services;
using UnitConversion.Core.Strategies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Unit Conversion API",
        Description = "A production-grade ASP.NET Core Web API for converting between different units of measurement. " +
                      "Supports Length, Temperature, and Weight conversions using Clean Architecture and Strategy Pattern.",
        Contact = new OpenApiContact
        {
            Name = "API Support",
            Email = "support@unitconversion.api"
        }
    });

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<IValidator<ConversionRequest>, ConversionRequestValidator>();

builder.Services.AddScoped<IConversionStrategy, LengthConversionStrategy>();
builder.Services.AddScoped<IConversionStrategy, TemperatureConversionStrategy>();
builder.Services.AddScoped<IConversionStrategy, WeightConversionStrategy>();

builder.Services.AddScoped<IConversionStrategyFactory, ConversionStrategyFactory>();

builder.Services.AddScoped<IConversionService, ConversionService>();

builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Unit Conversion API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
