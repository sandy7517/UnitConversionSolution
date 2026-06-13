# Testing Guide

Comprehensive guide for testing the Unit Conversion API at all levels.

## Table of Contents

1. [Manual Testing](#manual-testing)
2. [Unit Testing Framework](#unit-testing-framework)
3. [Integration Testing](#integration-testing)
4. [Performance Testing](#performance-testing)
5. [Security Testing](#security-testing)
6. [Test Data & Scenarios](#test-data--scenarios)

---

## Manual Testing

### Using Swagger UI (Recommended for Development)

1. **Start the application**
   ```bash
   cd UnitConversion.Api
   dotnet run
   ```

2. **Open Swagger UI**
   - Navigate to: `https://localhost:5001`
   - The interactive API documentation will load

3. **Test a conversion**
   - Expand `POST /api/conversions`
   - Click "Try it out"
   - Enter test data
   - Click "Execute"
   - View the response

### Using cURL

**Length Conversion**
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 100,
    "sourceUnit": "Meter",
    "targetUnit": "Foot"
  }'
```

**Temperature Conversion**
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 0,
    "sourceUnit": "Celsius",
    "targetUnit": "Fahrenheit"
  }'
```

**Invalid Request (Testing Validation)**
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 100,
    "sourceUnit": "",
    "targetUnit": "Foot"
  }'
```

**Get Supported Units**
```bash
curl -X GET "https://localhost:5001/api/conversions/supported-units"
```

**Health Check**
```bash
curl -X GET "https://localhost:5001/api/conversions/health"
```

### Using PowerShell

```powershell
# Test conversion
$body = @{
    value = 10
    sourceUnit = "Kilogram"
    targetUnit = "Pound"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body

$response | ConvertTo-Json -Depth 3

# Test supported units
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions/supported-units" -Method Get
```

---

## Unit Testing Framework

### Setup Unit Tests Project

1. **Create test project**
   ```bash
   dotnet new xunit -n UnitConversion.Tests
   cd UnitConversion.Tests
   dotnet add reference ../UnitConversion.Core/UnitConversion.Core.csproj
   dotnet add package Moq
   dotnet add package FluentAssertions
   ```

### Example Unit Tests

**LengthConversionStrategyTests.cs**
```csharp
using FluentAssertions;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Strategies;
using Xunit;

namespace UnitConversion.Tests.Strategies;

public class LengthConversionStrategyTests
{
    private readonly LengthConversionStrategy _strategy;

    public LengthConversionStrategyTests()
    {
        _strategy = new LengthConversionStrategy();
    }

    [Theory]
    [InlineData(1, "Meter", "Foot", 3.28084)]
    [InlineData(1, "Kilometer", "Meter", 1000)]
    [InlineData(12, "Inch", "Foot", 1)]
    [InlineData(1, "Foot", "Inch", 12)]
    public void Convert_ValidLengthUnits_ReturnsCorrectValue(
        double value, string source, string target, double expected)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = value,
            SourceUnit = source,
            TargetUnit = target
        };

        // Act
        var result = _strategy.Convert(request);

        // Assert
        result.TargetValue.Should().BeApproximately(expected, 0.0001);
        result.SourceUnit.Should().Be(source);
        result.TargetUnit.Should().Be(target);
    }

    [Fact]
    public void Convert_InvalidSourceUnit_ThrowsException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            SourceUnit = "InvalidUnit",
            TargetUnit = "Meter"
        };

        // Act & Assert
        Assert.Throws<InvalidConversionInputException>(() => _strategy.Convert(request));
    }

    [Theory]
    [InlineData("Meter", "Foot", true)]
    [InlineData("Kilometer", "Inch", true)]
    [InlineData("Meter", "Celsius", false)]
    [InlineData("InvalidUnit", "Meter", false)]
    public void CanConvert_VariousUnits_ReturnsExpectedResult(
        string source, string target, bool expected)
    {
        // Act
        var result = _strategy.CanConvert(source, target);

        // Assert
        result.Should().Be(expected);
    }
}
```

**TemperatureConversionStrategyTests.cs**
```csharp
using FluentAssertions;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Strategies;
using Xunit;

namespace UnitConversion.Tests.Strategies;

public class TemperatureConversionStrategyTests
{
    private readonly TemperatureConversionStrategy _strategy;

    public TemperatureConversionStrategyTests()
    {
        _strategy = new TemperatureConversionStrategy();
    }

    [Theory]
    [InlineData(0, "Celsius", "Fahrenheit", 32)]
    [InlineData(100, "Celsius", "Fahrenheit", 212)]
    [InlineData(32, "Fahrenheit", "Celsius", 0)]
    [InlineData(0, "Celsius", "Kelvin", 273.15)]
    [InlineData(273.15, "Kelvin", "Celsius", 0)]
    [InlineData(-40, "Celsius", "Fahrenheit", -40)]
    public void Convert_ValidTemperatureUnits_ReturnsCorrectValue(
        double value, string source, string target, double expected)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = value,
            SourceUnit = source,
            TargetUnit = target
        };

        // Act
        var result = _strategy.Convert(request);

        // Assert
        result.TargetValue.Should().BeApproximately(expected, 0.01);
    }
}
```

**ConversionServiceTests.cs**
```csharp
using FluentAssertions;
using Moq;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;
using UnitConversion.Core.Services;
using Xunit;

namespace UnitConversion.Tests.Services;

public class ConversionServiceTests
{
    private readonly Mock<IConversionStrategyFactory> _mockFactory;
    private readonly Mock<IConversionStrategy> _mockStrategy;
    private readonly ConversionService _service;

    public ConversionServiceTests()
    {
        _mockFactory = new Mock<IConversionStrategyFactory>();
        _mockStrategy = new Mock<IConversionStrategy>();
        _service = new ConversionService(_mockFactory.Object);
    }

    [Fact]
    public async Task ConvertAsync_ValidRequest_ReturnsResult()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            SourceUnit = "Meter",
            TargetUnit = "Foot"
        };

        var expectedResult = new ConversionResult
        {
            SourceValue = 100,
            SourceUnit = "Meter",
            TargetValue = 328.084,
            TargetUnit = "Foot"
        };

        _mockFactory
            .Setup(f => f.GetStrategy("Meter", "Foot"))
            .Returns(_mockStrategy.Object);

        _mockStrategy
            .Setup(s => s.Convert(request))
            .Returns(expectedResult);

        // Act
        var result = await _service.ConvertAsync(request);

        // Assert
        result.Should().BeEquivalentTo(expectedResult);
        _mockFactory.Verify(f => f.GetStrategy("Meter", "Foot"), Times.Once);
        _mockStrategy.Verify(s => s.Convert(request), Times.Once);
    }

    [Fact]
    public async Task ConvertAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => _service.ConvertAsync(null!));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public async Task ConvertAsync_InvalidValue_ThrowsException(double invalidValue)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = invalidValue,
            SourceUnit = "Meter",
            TargetUnit = "Foot"
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidConversionInputException>(
            () => _service.ConvertAsync(request));
    }

    [Fact]
    public async Task GetSupportedUnitsAsync_ReturnsAllCategories()
    {
        // Act
        var result = await _service.GetSupportedUnitsAsync();

        // Assert
        result.Should().ContainKey("Length");
        result.Should().ContainKey("Temperature");
        result.Should().ContainKey("Weight");
        result["Length"].Should().Contain("Meter");
        result["Temperature"].Should().Contain("Celsius");
        result["Weight"].Should().Contain("Kilogram");
    }
}
```

### Running Unit Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true

# Run specific test
dotnet test --filter "FullyQualifiedName~LengthConversionStrategyTests"

# Run with detailed output
dotnet test -v detailed
```

---

## Integration Testing

### Setup Integration Tests

**UnitConversion.IntegrationTests.csproj**
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="8.0.0" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.6.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.5" />
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\UnitConversion.Api\UnitConversion.Api.csproj" />
  </ItemGroup>
</Project>
```

**ConversionsControllerIntegrationTests.cs**
```csharp
using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversion.Core.Entities;
using Xunit;

namespace UnitConversion.IntegrationTests;

public class ConversionsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_Conversion_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            SourceUnit = "Meter",
            TargetUnit = "Foot"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
        result.Should().NotBeNull();
        result!.SourceValue.Should().Be(100);
        result.TargetValue.Should().BeApproximately(328.084, 0.001);
    }

    [Fact]
    public async Task POST_Conversion_InvalidUnit_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Value = 100,
            SourceUnit = "InvalidUnit",
            TargetUnit = "Meter"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversions", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GET_SupportedUnits_ReturnsAllCategories()
    {
        // Act
        var response = await _client.GetAsync("/api/conversions/supported-units");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, List<string>>>();
        result.Should().NotBeNull();
        result!.Should().ContainKey("Length");
        result.Should().ContainKey("Temperature");
        result.Should().ContainKey("Weight");
    }

    [Fact]
    public async Task GET_Health_ReturnsHealthy()
    {
        // Act
        var response = await _client.GetAsync("/api/conversions/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
```

---

## Performance Testing

### Using Apache Bench (ab)

```bash
# Install Apache Bench
sudo apt-get install apache2-utils

# Test with 1000 requests, 10 concurrent
ab -n 1000 -c 10 -p request.json -T application/json \
  https://localhost:5001/api/conversions
```

**request.json**
```json
{
  "value": 100,
  "sourceUnit": "Meter",
  "targetUnit": "Foot"
}
```

### Using k6 (Recommended)

**load-test.js**
```javascript
import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  stages: [
    { duration: '30s', target: 20 },  // Ramp up to 20 users
    { duration: '1m', target: 20 },   // Stay at 20 users
    { duration: '30s', target: 0 },   // Ramp down to 0 users
  ],
};

export default function () {
  const url = 'https://localhost:5001/api/conversions';
  const payload = JSON.stringify({
    value: 100,
    sourceUnit: 'Meter',
    targetUnit: 'Foot',
  });

  const params = {
    headers: {
      'Content-Type': 'application/json',
    },
  };

  const response = http.post(url, payload, params);

  check(response, {
    'status is 200': (r) => r.status === 200,
    'response time < 200ms': (r) => r.timings.duration < 200,
  });

  sleep(1);
}
```

**Run k6 test**
```bash
k6 run load-test.js
```

### Using BenchmarkDotNet

**ConversionBenchmarks.cs**
```csharp
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using UnitConversion.Core.Entities;
using UnitConversion.Core.Strategies;

namespace UnitConversion.Benchmarks;

[MemoryDiagnoser]
public class ConversionBenchmarks
{
    private readonly LengthConversionStrategy _lengthStrategy = new();
    private readonly TemperatureConversionStrategy _tempStrategy = new();
    private readonly WeightConversionStrategy _weightStrategy = new();

    [Benchmark]
    public void LengthConversion_MeterToFoot()
    {
        var request = new ConversionRequest
        {
            Value = 100,
            SourceUnit = "Meter",
            TargetUnit = "Foot"
        };
        _lengthStrategy.Convert(request);
    }

    [Benchmark]
    public void TemperatureConversion_CelsiusToFahrenheit()
    {
        var request = new ConversionRequest
        {
            Value = 0,
            SourceUnit = "Celsius",
            TargetUnit = "Fahrenheit"
        };
        _tempStrategy.Convert(request);
    }

    [Benchmark]
    public void WeightConversion_KilogramToPound()
    {
        var request = new ConversionRequest
        {
            Value = 70,
            SourceUnit = "Kilogram",
            TargetUnit = "Pound"
        };
        _weightStrategy.Convert(request);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        BenchmarkRunner.Run<ConversionBenchmarks>();
    }
}
```

---

## Security Testing

### OWASP ZAP Testing

1. **Install OWASP ZAP**
2. **Configure proxy**
3. **Start passive scan**
4. **Run active scan**
5. **Review vulnerabilities**

### SQL Injection Testing (N/A - No Database)

Not applicable for current version as there's no database.

### Input Validation Testing

**Test cases**:
```bash
# Null values
curl -X POST https://localhost:5001/api/conversions \
  -H "Content-Type: application/json" \
  -d '{"value": null, "sourceUnit": "Meter", "targetUnit": "Foot"}'

# Empty strings
curl -X POST https://localhost:5001/api/conversions \
  -H "Content-Type: application/json" \
  -d '{"value": 100, "sourceUnit": "", "targetUnit": "Foot"}'

# Very large numbers
curl -X POST https://localhost:5001/api/conversions \
  -H "Content-Type: application/json" \
  -d '{"value": 9999999999999, "sourceUnit": "Meter", "targetUnit": "Foot"}'

# Negative numbers (should work)
curl -X POST https://localhost:5001/api/conversions \
  -H "Content-Type: application/json" \
  -d '{"value": -100, "sourceUnit": "Celsius", "targetUnit": "Fahrenheit"}'

# NaN and Infinity
curl -X POST https://localhost:5001/api/conversions \
  -H "Content-Type: application/json" \
  -d '{"value": NaN, "sourceUnit": "Meter", "targetUnit": "Foot"}'
```

---

## Test Data & Scenarios

### Conversion Test Cases

**Length Conversions**
| Value | Source | Target | Expected Result |
|-------|--------|--------|-----------------|
| 1 | Meter | Foot | 3.28084 |
| 1 | Kilometer | Meter | 1000 |
| 12 | Inch | Foot | 1 |
| 1 | Foot | Inch | 12 |
| 5280 | Foot | Kilometer | 1.609344 |

**Temperature Conversions**
| Value | Source | Target | Expected Result |
|-------|--------|--------|-----------------|
| 0 | Celsius | Fahrenheit | 32 |
| 100 | Celsius | Fahrenheit | 212 |
| 32 | Fahrenheit | Celsius | 0 |
| 0 | Celsius | Kelvin | 273.15 |
| 273.15 | Kelvin | Celsius | 0 |
| -40 | Celsius | Fahrenheit | -40 |

**Weight Conversions**
| Value | Source | Target | Expected Result |
|-------|--------|--------|-----------------|
| 1 | Kilogram | Pound | 2.204623 |
| 1 | Pound | Ounce | 16 |
| 1000 | Ounce | Kilogram | 28.349523 |

### Error Scenarios

| Scenario | Expected Status | Expected Error |
|----------|----------------|----------------|
| Empty source unit | 400 | Validation Error |
| Invalid unit name | 400 | Validation Error |
| Cross-category conversion | 400 | Unsupported Conversion |
| Null request | 400 | Bad Request |
| NaN value | 400 | Invalid Input |

---

## Continuous Integration Testing

### GitHub Actions Workflow

**.github/workflows/test.yml**
```yaml
name: Run Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main ]

jobs:
  test:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v3

    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x

    - name: Restore dependencies
      run: dotnet restore

    - name: Build
      run: dotnet build --no-restore

    - name: Run Unit Tests
      run: dotnet test --no-build --verbosity normal --logger "trx;LogFileName=test-results.trx"

    - name: Publish Test Results
      uses: EnricoMi/publish-unit-test-result-action@v2
      if: always()
      with:
        files: '**/test-results.trx'
```

---

## Test Coverage Goals

- **Unit Tests**: > 80% code coverage
- **Integration Tests**: All API endpoints
- **Performance Tests**: < 100ms average response time
- **Security Tests**: No critical vulnerabilities

---

## Reporting

### Generate Test Coverage Report

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Install ReportGenerator
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report
reportgenerator -reports:coverage.opencover.xml -targetdir:coverage-report

# Open report
open coverage-report/index.html
```

---

## Best Practices

1. **Write tests first (TDD)** when adding new features
2. **Test edge cases** (null, empty, very large/small values)
3. **Use meaningful test names** that describe what is being tested
4. **Keep tests independent** - no shared state between tests
5. **Mock external dependencies** to isolate units under test
6. **Run tests frequently** - ideally on every commit
7. **Maintain test data** in a central location
8. **Document test scenarios** for complex business logic

---

For questions about testing, refer to the main README.md or contact the development team.
