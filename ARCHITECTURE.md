# Architecture Documentation

## System Architecture Overview

This document provides an in-depth look at the architectural decisions and patterns used in the Unit Conversion API.

## Layered Architecture

```
???????????????????????????????????????????????????????????????
?                      API Layer (Presentation)                ?
?  ????????????????  ????????????????  ????????????????      ?
?  ? Controllers  ?  ?  Middleware  ?  ?  Validators  ?      ?
?  ????????????????  ????????????????  ????????????????      ?
???????????????????????????????????????????????????????????????
                            ?
???????????????????????????????????????????????????????????????
?                  Application Layer (Services)                ?
?  ????????????????  ????????????????                         ?
?  ?   Services   ?  ?   Factories  ?                         ?
?  ????????????????  ????????????????                         ?
???????????????????????????????????????????????????????????????
                            ?
???????????????????????????????????????????????????????????????
?                    Domain Layer (Core)                       ?
?  ????????????????  ????????????????  ????????????????      ?
?  ?  Entities    ?  ?  Interfaces  ?  ?  Strategies  ?      ?
?  ????????????????  ????????????????  ????????????????      ?
?  ????????????????  ????????????????                         ?
?  ?    Enums     ?  ?  Exceptions  ?                         ?
?  ????????????????  ????????????????                         ?
???????????????????????????????????????????????????????????????
```

## Project Structure

### UnitConversion.Core (Domain & Application)

**Purpose**: Contains all business logic and domain models. This layer has no dependencies on external frameworks.

**Components**:

- **Entities**: Domain models representing requests and results
  - `ConversionRequest`: Input data for conversion
  - `ConversionResult`: Output data from conversion

- **Enums**: Strongly-typed unit definitions
  - `UnitType`: Category enumeration
  - `LengthUnit`, `TemperatureUnit`, `WeightUnit`: Unit-specific enums

- **Interfaces**: Contracts for services and strategies
  - `IConversionService`: Main service contract
  - `IConversionStrategy`: Strategy pattern interface
  - `IConversionStrategyFactory`: Factory pattern interface

- **Strategies**: Conversion implementations
  - `LengthConversionStrategy`: Handles length conversions
  - `TemperatureConversionStrategy`: Handles temperature conversions
  - `WeightConversionStrategy`: Handles weight conversions

- **Factories**: Strategy selection logic
  - `ConversionStrategyFactory`: Selects appropriate strategy

- **Services**: Business logic orchestration
  - `ConversionService`: Main conversion orchestrator

- **Exceptions**: Domain-specific exceptions
  - `UnsupportedConversionException`: Invalid conversion attempt
  - `InvalidConversionInputException`: Invalid input data

### UnitConversion.Api (Infrastructure & Presentation)

**Purpose**: ASP.NET Core Web API exposing the domain functionality via HTTP endpoints.

**Components**:

- **Controllers**: HTTP endpoint definitions
  - `ConversionsController`: RESTful API endpoints

- **Middleware**: Cross-cutting concerns
  - `GlobalExceptionHandler`: Centralized error handling

- **Validators**: Input validation
  - `ConversionRequestValidator`: FluentValidation rules

- **Configuration**: Startup and DI registration
  - `Program.cs`: Application entry point and service registration

## Design Patterns in Detail

### 1. Strategy Pattern

**Intent**: Define a family of algorithms, encapsulate each one, and make them interchangeable.

**Implementation**:

```
IConversionStrategy (Interface)
    ??? LengthConversionStrategy
    ??? TemperatureConversionStrategy
    ??? WeightConversionStrategy
```

**Benefits**:
- Each conversion type is independent
- New strategies can be added without modifying existing code
- Strategies can be tested in isolation
- Runtime selection based on input

**Example Extension**:
To add Volume conversions:
1. Create `VolumeUnit` enum
2. Create `VolumeConversionStrategy` implementing `IConversionStrategy`
3. Register in DI container
4. No changes to controllers or other strategies needed

### 2. Factory Pattern

**Intent**: Provide an interface for creating objects, but let subclasses decide which class to instantiate.

**Implementation**:

```csharp
public class ConversionStrategyFactory : IConversionStrategyFactory
{
    private readonly IEnumerable<IConversionStrategy> _strategies;

    public IConversionStrategy GetStrategy(string sourceUnit, string targetUnit)
    {
        return _strategies.FirstOrDefault(s => s.CanConvert(sourceUnit, targetUnit));
    }
}
```

**Benefits**:
- Centralized strategy selection logic
- Automatic discovery via DI
- Easy to extend with new strategies

### 3. Dependency Injection

**Intent**: Achieve Inversion of Control between classes and their dependencies.

**Implementation**: All dependencies are injected via constructors and registered in `Program.cs`.

**Benefits**:
- Loose coupling
- Easy unit testing (mocking dependencies)
- Centralized configuration
- Lifetime management

### 4. Repository Pattern (Future Extension)

For persistence layer:
```
IConversionHistoryRepository
    ??? ConversionHistoryRepository (EF Core implementation)
```

## SOLID Principles Application

### Single Responsibility Principle (SRP)
- Each strategy handles only one type of conversion
- Controllers only handle HTTP concerns
- Services only contain business logic
- Validators only validate input

### Open/Closed Principle (OCP)
- System is open for extension (new strategies) but closed for modification
- Adding new unit types doesn't require changing existing code

### Liskov Substitution Principle (LSP)
- All strategies are interchangeable through `IConversionStrategy`
- Any strategy can be used wherever `IConversionStrategy` is expected

### Interface Segregation Principle (ISP)
- Small, focused interfaces (`IConversionStrategy`, `IConversionService`)
- Clients don't depend on interfaces they don't use

### Dependency Inversion Principle (DIP)
- High-level modules (controllers) depend on abstractions (interfaces)
- Low-level modules (strategies) implement abstractions
- No direct dependencies on concrete implementations

## Data Flow

### Conversion Request Flow

```
1. HTTP Request ? Controller
   ?
2. Controller ? Validator (FluentValidation)
   ?
3. Controller ? IConversionService
   ?
4. ConversionService ? IConversionStrategyFactory
   ?
5. Factory ? IConversionStrategy (specific implementation)
   ?
6. Strategy ? Performs Calculation
   ?
7. Strategy ? Returns ConversionResult
   ?
8. Controller ? Returns HTTP Response
```

### Error Handling Flow

```
1. Exception Thrown (anywhere in application)
   ?
2. GlobalExceptionHandler (IExceptionHandler)
   ?
3. Exception Type Matching
   ?
4. Create RFC 7807 ProblemDetails
   ?
5. Log Error with TraceId
   ?
6. Return Structured Error Response
```

## Conversion Algorithm

### Length & Weight (Linear Conversions)

Uses a **base unit approach**:

```
Source Value ? Convert to Base Unit ? Convert to Target Unit
```

Example: Feet to Inches
```
10 feet ? 10 × 0.3048 = 3.048 meters ? 3.048 / 0.0254 = 120 inches
```

### Temperature (Non-linear Conversions)

Uses **Celsius as intermediate**:

```
Source ? Celsius ? Target
```

Example: Fahrenheit to Kelvin
```
32°F ? (32 - 32) × 5/9 = 0°C ? 0 + 273.15 = 273.15K
```

**Formulas**:
- Fahrenheit to Celsius: `(F - 32) × 5/9`
- Celsius to Fahrenheit: `C × 9/5 + 32`
- Kelvin to Celsius: `K - 273.15`
- Celsius to Kelvin: `C + 273.15`

## Scalability Considerations

### Horizontal Scaling
- **Stateless Design**: No in-memory state; can run multiple instances
- **Load Balancer Ready**: All instances are identical
- **Container-Friendly**: Designed for Docker/Kubernetes deployment

### Performance Optimizations (Future)
1. **Response Caching**: Cache common conversions (e.g., 0°C to 32°F)
2. **Lookup Tables**: Pre-calculate common conversion factors
3. **Async Operations**: Already async-ready for I/O operations
4. **Connection Pooling**: If database is added

### Extensibility Points
1. **New Unit Categories**: Add new strategies
2. **Custom Conversion Logic**: Implement `IConversionStrategy`
3. **Persistence**: Add repository layer
4. **Authentication**: Add middleware
5. **Rate Limiting**: Add middleware
6. **Caching**: Add caching service

## Security Considerations

### Current Implementation
- Input validation (FluentValidation)
- Type-safe enums (prevent injection)
- Exception handling (no sensitive info leakage)
- HTTPS enforcement

### Future Enhancements
- API key authentication
- Rate limiting per client
- CORS configuration
- Input sanitization for logging
- SQL injection prevention (when DB is added)
- OWASP Top 10 compliance

## Testing Strategy

### Unit Tests (Recommended)
- **Strategy Tests**: Test each conversion independently
  ```csharp
  [Fact]
  public void LengthStrategy_ConvertMeterToFoot_ReturnsCorrectValue()
  {
      // Arrange
      var strategy = new LengthConversionStrategy();
      var request = new ConversionRequest 
      { 
          Value = 1, 
          SourceUnit = "Meter", 
          TargetUnit = "Foot" 
      };

      // Act
      var result = strategy.Convert(request);

      // Assert
      Assert.Equal(3.28084, result.TargetValue, 5);
  }
  ```

- **Factory Tests**: Test strategy selection
- **Service Tests**: Test orchestration logic
- **Validator Tests**: Test validation rules

### Integration Tests (Recommended)
- **API Endpoint Tests**: Test full request/response cycle
  ```csharp
  [Fact]
  public async Task POST_Conversion_ReturnsSuccessStatusCode()
  {
      // Arrange
      var client = _factory.CreateClient();
      var request = new ConversionRequest { /* ... */ };

      // Act
      var response = await client.PostAsJsonAsync("/api/conversions", request);

      // Assert
      response.EnsureSuccessStatusCode();
  }
  ```

- **Error Handling Tests**: Test exception scenarios
- **Validation Tests**: Test invalid inputs

## Monitoring & Observability

### Logging
- **Structured Logging**: JSON format for log aggregation
- **Log Levels**: Information, Warning, Error
- **Correlation IDs**: TraceId for request tracking

### Metrics (Future)
- Request count by endpoint
- Response time percentiles (p50, p95, p99)
- Error rate by type
- Conversion type distribution

### Health Checks
- Basic health endpoint: `/api/conversions/health`
- Future: Dependency health (database, cache)

## Deployment Architecture

### Development
```
Developer Machine
  ??? IIS Express / Kestrel
      ??? Port 5001 (HTTPS), 5000 (HTTP)
```

### Production (Recommended)
```
Load Balancer
  ??? App Server 1 (Docker Container)
  ??? App Server 2 (Docker Container)
  ??? App Server N (Docker Container)
      ?
  Shared Cache (Redis)
      ?
  Database (PostgreSQL/SQL Server)
```

## Configuration Management

### appsettings.json Hierarchy
- `appsettings.json`: Base configuration
- `appsettings.Development.json`: Development overrides
- `appsettings.Production.json`: Production overrides
- Environment variables: Runtime overrides

### Secrets Management
- Development: User Secrets
- Production: Azure Key Vault / AWS Secrets Manager

## API Versioning Strategy (Future)

### URL-based Versioning
```
/api/v1/conversions
/api/v2/conversions
```

### Header-based Versioning
```
X-API-Version: 1.0
```

## Backward Compatibility

When making changes:
1. **Additive Changes**: Safe (new units, new endpoints)
2. **Breaking Changes**: Requires version bump
   - Removing units
   - Changing response format
   - Changing validation rules

## Performance Benchmarks (Expected)

- **Average Response Time**: < 50ms
- **95th Percentile**: < 100ms
- **Throughput**: > 1000 requests/second per instance
- **Memory Usage**: < 100MB per instance

## Disaster Recovery

### Stateless Design Benefits
- No data loss on instance failure
- Instant failover to healthy instances
- No need for session persistence

### Future: With Database
- Regular backups
- Read replicas
- Point-in-time recovery

## Conclusion

This architecture provides a solid foundation for a production-grade unit conversion API. It emphasizes:
- **Maintainability**: Clear separation of concerns
- **Extensibility**: Easy to add new features
- **Testability**: All components can be tested in isolation
- **Scalability**: Designed to handle growth
- **Reliability**: Comprehensive error handling

The system is ready for team-based development and can scale to support hundreds of unit types without architectural changes.
