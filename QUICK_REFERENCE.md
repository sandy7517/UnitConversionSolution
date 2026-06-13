# Quick Reference Guide

Fast reference for common tasks with the Unit Conversion API.

## API Endpoints

### Convert Units
```
POST /api/conversions
Content-Type: application/json

{
  "value": 100,
  "sourceUnit": "Meter",
  "targetUnit": "Foot"
}
```

### Get Supported Units
```
GET /api/conversions/supported-units
```

### Health Check
```
GET /api/conversions/health
```

## Supported Units

| Category | Units |
|----------|-------|
| **Length** | Meter, Foot, Inch, Kilometer |
| **Temperature** | Celsius, Fahrenheit, Kelvin |
| **Weight** | Kilogram, Pound, Ounce |

## Common Conversions

### Length
- 1 Meter = 3.28084 Feet
- 1 Kilometer = 1000 Meters
- 1 Foot = 12 Inches

### Temperature
- 0°C = 32°F = 273.15K
- 100°C = 212°F = 373.15K

### Weight
- 1 Kilogram = 2.204623 Pounds
- 1 Pound = 16 Ounces

## Quick Start Commands

### Run Locally
```bash
cd UnitConversion.Api
dotnet run
```
Access at: `https://localhost:5001`

### Run with Docker
```bash
docker-compose up -d
```
Access at: `http://localhost:8080`

### Build Solution
```bash
dotnet build
```

### Run Tests
```bash
dotnet test
```

## cURL Examples

### Meter to Foot
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{"value": 10, "sourceUnit": "Meter", "targetUnit": "Foot"}'
```

### Celsius to Fahrenheit
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{"value": 25, "sourceUnit": "Celsius", "targetUnit": "Fahrenheit"}'
```

### Kilogram to Pound
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{"value": 70, "sourceUnit": "Kilogram", "targetUnit": "Pound"}'
```

## PowerShell Example
```powershell
$body = @{ value = 100; sourceUnit = "Meter"; targetUnit = "Foot" } | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" -Method Post -ContentType "application/json" -Body $body
```

## Error Codes

| Status | Description |
|--------|-------------|
| 200 | Success |
| 400 | Bad Request (validation error or unsupported conversion) |
| 500 | Internal Server Error |

## Adding New Unit Types

1. Create enum in `UnitConversion.Core/Enums/`
2. Create strategy in `UnitConversion.Core/Strategies/`
3. Register in `Program.cs`: `builder.Services.AddScoped<IConversionStrategy, YourStrategy>()`
4. Update `GetSupportedUnitsAsync()` in `ConversionService.cs`

## Environment Variables

```bash
ASPNETCORE_ENVIRONMENT=Development|Production
ASPNETCORE_URLS=http://+:8080
```

## Project Structure
```
??? UnitConversion.Api/         # Web API & Controllers
?   ??? Controllers/
?   ??? Middleware/
?   ??? Validators/
??? UnitConversion.Core/        # Business Logic
    ??? Entities/
    ??? Enums/
    ??? Interfaces/
    ??? Services/
    ??? Strategies/
    ??? Factories/
```

## Useful Links

- **Swagger UI**: https://localhost:5001 (Development)
- **Health Check**: /api/conversions/health
- **GitHub**: [Your Repository URL]
- **Documentation**: See README.md, ARCHITECTURE.md, API_EXAMPLES.md

## Troubleshooting

### Port Already in Use
Change port in `appsettings.json` or use:
```bash
dotnet run --urls "https://localhost:5002"
```

### Build Errors
```bash
dotnet clean
dotnet restore
dotnet build
```

### Container Not Starting
```bash
docker logs unitconversion-api
```

## Support

- Check full documentation in README.md
- Review architecture in ARCHITECTURE.md
- See deployment guide in DEPLOYMENT.md
- Testing guide in TESTING.md
