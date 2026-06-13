# Unit Conversion API

A production-grade ASP.NET Core 8 Web API for converting between different units of measurement. Built with Clean Architecture principles, Domain-Driven Design (DDD), and the Strategy Pattern for maximum extensibility and maintainability.

## Overview

This API provides a robust, scalable solution for unit conversions across multiple measurement categories. It demonstrates enterprise-level software engineering practices suitable for team-based development and long-term maintenance.

### Supported Conversions

- **Length**: Meter, Foot, Inch, Kilometer
- **Temperature**: Celsius, Fahrenheit, Kelvin
- **Weight/Mass**: Kilogram, Pound, Ounce

## Architecture & Design

### Clean Architecture / DDD Structure

The solution is organized into two main projects following Clean Architecture principles:

```
UnitConversion.Api/          # API/Presentation Layer
??? Controllers/             # API endpoints
??? Middleware/              # Global exception handling
??? Validators/              # Request validation
??? Program.cs               # Application entry point & DI configuration

UnitConversion.Core/         # Domain & Application Layer
??? Entities/                # Domain models
??? Enums/                   # Strongly-typed unit definitions
??? Exceptions/              # Custom domain exceptions
??? Interfaces/              # Contracts/abstractions
??? Services/                # Business logic
??? Strategies/              # Conversion strategy implementations
??? Factories/               # Strategy factory
```

### Key Design Patterns

#### Strategy Pattern
Each unit category (Length, Temperature, Weight) is implemented as a separate strategy class implementing the `IConversionStrategy` interface. This allows:
- **Easy Extension**: Add new unit types by creating new strategy classes without modifying existing code (Open/Closed Principle)
- **Separation of Concerns**: Each strategy handles its own conversion logic
- **Scalability**: Can easily scale to hundreds of units and conversion types

#### Factory Pattern
The `ConversionStrategyFactory` dynamically selects the appropriate conversion strategy based on the input units. This centralizes strategy selection logic and makes the system easy to extend.

#### Dependency Injection
All services and strategies are registered in the DI container, promoting loose coupling and testability.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Visual Studio 2022 (optional) or any code editor
- Command-line terminal (PowerShell, CMD, or Bash)

### Running the Application

#### Option 1: Using .NET CLI

1. **Clone or navigate to the project directory**

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the API**
   ```bash
   cd UnitConversion.Api
   dotnet run
   ```

5. **Access Swagger UI**
   - Open your browser and navigate to: `https://localhost:5001` or `http://localhost:5000`
   - Swagger UI will open automatically in Development mode
   - The API documentation will be displayed interactively

#### Option 2: Using Visual Studio

1. Open `UnitConversion.sln` in Visual Studio 2022
2. Set `UnitConversion.Api` as the startup project (right-click project ? Set as Startup Project)
3. Press `F5` or click the "Run" button
4. Swagger UI will open automatically in your default browser

### Testing the API

#### Using Swagger UI (Recommended)

1. Navigate to the Swagger UI (opens automatically when running in Development mode)
2. Expand the `POST /api/conversions` endpoint
3. Click "Try it out"
4. Enter a sample request:
   ```json
   {
     "value": 100,
     "sourceUnit": "Meter",
     "targetUnit": "Foot"
   }
   ```
5. Click "Execute"
6. View the response below

#### Using cURL

```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 100,
    "sourceUnit": "Celsius",
    "targetUnit": "Fahrenheit"
  }'
```

#### Using PowerShell

```powershell
$body = @{
    value = 10
    sourceUnit = "Kilogram"
    targetUnit = "Pound"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body
```

### Sample API Requests & Responses

#### Length Conversion
**Request:**
```json
POST /api/conversions
{
  "value": 1000,
  "sourceUnit": "Meter",
  "targetUnit": "Kilometer"
}
```

**Response:**
```json
{
  "sourceValue": 1000,
  "sourceUnit": "Meter",
  "targetValue": 1,
  "targetUnit": "Kilometer",
  "formattedResult": "1000 Meter = 1 Kilometer"
}
```

#### Temperature Conversion
**Request:**
```json
POST /api/conversions
{
  "value": 0,
  "sourceUnit": "Celsius",
  "targetUnit": "Fahrenheit"
}
```

**Response:**
```json
{
  "sourceValue": 0,
  "sourceUnit": "Celsius",
  "targetValue": 32,
  "targetUnit": "Fahrenheit",
  "formattedResult": "0 Celsius = 32 Fahrenheit"
}
```

#### Weight Conversion
**Request:**
```json
POST /api/conversions
{
  "value": 5,
  "sourceUnit": "Kilogram",
  "targetUnit": "Pound"
}
```

**Response:**
```json
{
  "sourceValue": 5,
  "sourceUnit": "Kilogram",
  "targetValue": 11.023113,
  "targetUnit": "Pound",
  "formattedResult": "5 Kilogram = 11.023113 Pound"
}
```

#### Get Supported Units
**Request:**
```
GET /api/conversions/supported-units
```

**Response:**
```json
{
  "Length": ["Meter", "Foot", "Inch", "Kilometer"],
  "Temperature": ["Celsius", "Fahrenheit", "Kelvin"],
  "Weight": ["Kilogram", "Pound", "Ounce"]
}
```

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/conversions` | Convert a value from one unit to another |
| GET | `/api/conversions/supported-units` | Get all supported units by category |
| GET | `/api/conversions/health` | Health check endpoint |

## Production Features

### 1. Global Exception Handling
- Implements `IExceptionHandler` middleware for centralized error handling
- Returns RFC 7807 Problem Details for all errors
- Provides structured, consistent error responses
- Logs all exceptions with correlation IDs

### 2. Input Validation
- Uses FluentValidation for robust request validation
- Strongly-typed validation rules
- Clear, user-friendly validation error messages
- Prevents invalid data from reaching business logic

### 3. API Documentation
- Swagger/OpenAPI integration with XML comments
- Interactive API testing via Swagger UI
- Comprehensive endpoint descriptions and examples
- Automatically generated client SDKs possible

### 4. Type Safety
- Strongly-typed enums for all unit types
- Compile-time checking prevents string typos
- IntelliSense support for better developer experience

### 5. Logging
- Structured logging throughout the application
- Request/response logging in controllers
- Error logging in exception handler
- Configurable log levels

## Design Decisions & Trade-offs

### Why Strategy Pattern?

**Decision**: Implement each unit category (Length, Temperature, Weight) as a separate strategy class.

**Rationale**:
- **Extensibility**: New unit types can be added by creating new strategy classes and registering them in DI, without modifying existing code
- **Maintainability**: Each strategy is isolated, making it easy to understand, test, and modify
- **Scalability**: As the system grows to support hundreds of units, the pattern scales linearly without complexity explosion
- **Open/Closed Principle**: The system is open for extension but closed for modification

**Alternative Considered**: A single service with large switch statements.
- **Rejected because**: Would become unmaintainable with hundreds of units, violates SOLID principles, makes testing difficult

### Why Clean Architecture?

**Decision**: Separate concerns into Core (domain/business logic) and Api (infrastructure/presentation) projects.

**Rationale**:
- **Testability**: Business logic can be tested without dependencies on ASP.NET Core
- **Technology Independence**: Core logic doesn't depend on web frameworks
- **Team Collaboration**: Clear boundaries allow multiple developers to work in parallel
- **Long-term Maintenance**: Changes to UI/API don't affect business rules

### Why FluentValidation?

**Decision**: Use FluentValidation instead of data annotations.

**Rationale**:
- **Separation of Concerns**: Validation rules are separate from domain models
- **Reusability**: Validators can be composed and reused
- **Testability**: Validators can be unit tested independently
- **Expressiveness**: Complex validation rules are easier to express and read

**Trade-off**: Additional NuGet dependency, but the benefits outweigh the cost for production applications.

### Temperature Conversion Approach

**Decision**: Convert all temperatures to Celsius as an intermediate step, then to the target unit.

**Rationale**:
- **Simplicity**: Only need to maintain formulas for to/from Celsius
- **Accuracy**: Avoids compound rounding errors from multi-step conversions
- **Maintainability**: Adding a new temperature unit requires only two formulas (to and from Celsius)

### Error Handling Strategy

**Decision**: Use global exception handler with RFC 7807 Problem Details.

**Rationale**:
- **Consistency**: All errors return the same structured format
- **Standards Compliance**: RFC 7807 is an industry standard
- **Client-Friendly**: Provides machine-readable error information
- **Debuggability**: Includes trace IDs and detailed error context

## Future Enhancements

To extend this API for production use at scale:

1. **Add More Unit Categories**: Implement strategies for Volume, Area, Pressure, Speed, etc.
2. **Caching**: Add response caching for frequently requested conversions
3. **Rate Limiting**: Implement API rate limiting to prevent abuse
4. **Authentication**: Add API key or OAuth authentication
5. **Versioning**: Implement API versioning (e.g., `/api/v1/conversions`, `/api/v2/conversions`)
6. **Database Integration**: Store conversion history, custom user-defined units
7. **Batch Conversions**: Support converting multiple values in a single request
8. **Unit Tests**: Add comprehensive unit and integration tests
9. **Performance Monitoring**: Integrate Application Insights or similar APM tools
10. **Docker Support**: Add Dockerfile and docker-compose for containerization

## Contributing

When adding new unit types:

1. Create a new enum in `UnitConversion.Core/Enums/` (e.g., `VolumeUnit.cs`)
2. Create a new strategy in `UnitConversion.Core/Strategies/` implementing `IConversionStrategy`
3. Register the strategy in `Program.cs` with `builder.Services.AddScoped<IConversionStrategy, YourNewStrategy>()`
4. Update the `GetSupportedUnitsAsync()` method in `ConversionService.cs`
5. No changes needed to controllers or middleware!

## License

This is a demonstration project for educational purposes.

## Support

For questions or issues, please contact the development team.

---

**Built with ?? using ASP.NET Core 8, Clean Architecture, and SOLID principles.**
