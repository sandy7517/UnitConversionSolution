# Contributing to Unit Conversion API

Thank you for your interest in contributing to the Unit Conversion API! This document provides guidelines and instructions for contributing to this project.

## Table of Contents

1. [Code of Conduct](#code-of-conduct)
2. [Getting Started](#getting-started)
3. [Development Workflow](#development-workflow)
4. [Coding Standards](#coding-standards)
5. [Adding New Unit Types](#adding-new-unit-types)
6. [Testing Requirements](#testing-requirements)
7. [Pull Request Process](#pull-request-process)
8. [Branching Strategy](#branching-strategy)

---

## Code of Conduct

### Our Pledge

We are committed to providing a welcoming and inclusive environment for all contributors.

### Expected Behavior

- Be respectful and professional
- Accept constructive criticism gracefully
- Focus on what is best for the project
- Show empathy towards other team members

---

## Getting Started

### Prerequisites

- .NET 8 SDK or later
- Visual Studio 2022, VS Code, or JetBrains Rider
- Git
- Docker Desktop (optional, for containerization testing)

### Initial Setup

1. **Fork and clone the repository**
   ```bash
   git clone <repository-url>
   cd UnitConversionApi
   ```

2. **Install dependencies**
   ```bash
   dotnet restore
   ```

3. **Verify the build**
   ```bash
   dotnet build
   ```

4. **Run the application**
   ```bash
   cd UnitConversion.Api
   dotnet run
   ```

5. **Verify Swagger UI**
   - Open https://localhost:5001
   - Test the endpoints

---

## Development Workflow

### 1. Create a Feature Branch

```bash
git checkout -b feature/your-feature-name
```

### 2. Make Your Changes

Follow the coding standards and architecture patterns established in the project.

### 3. Test Your Changes

```bash
# Build
dotnet build

# Run tests (once test project is set up)
dotnet test

# Test manually via Swagger
cd UnitConversion.Api
dotnet run
```

### 4. Commit Your Changes

Use clear, descriptive commit messages:

```bash
git add .
git commit -m "Add volume conversion strategy for liters and gallons"
```

**Commit Message Format:**
```
<type>: <subject>

<body (optional)>

<footer (optional)>
```

**Types:**
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation changes
- `style`: Code style changes (formatting, etc.)
- `refactor`: Code refactoring
- `test`: Adding or updating tests
- `chore`: Maintenance tasks

**Examples:**
```
feat: Add volume conversion strategy

Implements conversion for Liter, Gallon, Milliliter, and Quart units.
Uses Liter as the base unit for all conversions.

Closes #123
```

### 5. Push and Create Pull Request

```bash
git push origin feature/your-feature-name
```

Then create a Pull Request on GitHub/Azure DevOps.

---

## Coding Standards

### C# Style Guidelines

Follow the [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions).

#### Key Points

1. **Naming Conventions**
   - PascalCase for classes, methods, properties, and public members
   - camelCase for local variables and private fields
   - Prefix private fields with underscore: `_myPrivateField`
   - Use meaningful, descriptive names

2. **Code Organization**
   - One class per file
   - File name matches class name
   - Group related functionality together
   - Use regions sparingly

3. **Comments**
   - Use XML documentation comments for public APIs
   - Explain "why", not "what"
   - Keep comments up-to-date with code changes

4. **Formatting**
   - Use 4 spaces for indentation (not tabs)
   - Opening braces on new line (Allman style)
   - Maximum line length: 120 characters

#### Example

```csharp
namespace UnitConversion.Core.Strategies;

/// <summary>
/// Strategy for converting between volume units.
/// </summary>
public class VolumeConversionStrategy : IConversionStrategy
{
    private readonly ILogger<VolumeConversionStrategy> _logger;

    public VolumeConversionStrategy(ILogger<VolumeConversionStrategy> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Gets the type of units this strategy handles.
    /// </summary>
    public string UnitType => nameof(UnitType.Volume);

    /// <summary>
    /// Converts a value from source unit to target unit.
    /// </summary>
    public ConversionResult Convert(ConversionRequest request)
    {
        // Implementation here
    }
}
```

### Architecture Principles

1. **SOLID Principles**
   - **S**ingle Responsibility: Each class has one reason to change
   - **O**pen/Closed: Open for extension, closed for modification
   - **L**iskov Substitution: Derived classes must be substitutable
   - **I**nterface Segregation: Many specific interfaces over one general
   - **D**ependency Inversion: Depend on abstractions, not concretions

2. **Clean Architecture**
   - Core layer has no dependencies on external frameworks
   - Dependencies point inward (from Api to Core, never the reverse)
   - Business logic isolated from infrastructure concerns

3. **Design Patterns**
   - Strategy Pattern for conversion algorithms
   - Factory Pattern for strategy selection
   - Dependency Injection for all dependencies

---

## Adding New Unit Types

Follow these steps to add a new unit category (e.g., Volume):

### Step 1: Create the Enum

**File:** `UnitConversion.Core/Enums/VolumeUnit.cs`

```csharp
namespace UnitConversion.Core.Enums;

/// <summary>
/// Represents supported volume units for conversion.
/// </summary>
public enum VolumeUnit
{
    Liter = 1,
    Gallon = 2,
    Milliliter = 3,
    Quart = 4
}
```

### Step 2: Create the Strategy

**File:** `UnitConversion.Core/Strategies/VolumeConversionStrategy.cs`

```csharp
using UnitConversion.Core.Entities;
using UnitConversion.Core.Enums;
using UnitConversion.Core.Exceptions;
using UnitConversion.Core.Interfaces;

namespace UnitConversion.Core.Strategies;

/// <summary>
/// Strategy for converting between volume units.
/// Uses Liter as the base unit for all conversions.
/// </summary>
public class VolumeConversionStrategy : IConversionStrategy
{
    public string UnitType => nameof(UnitType.Volume);

    private static readonly Dictionary<VolumeUnit, double> _toLiterConversionFactors = new()
    {
        { VolumeUnit.Liter, 1.0 },
        { VolumeUnit.Gallon, 3.78541 },
        { VolumeUnit.Milliliter, 0.001 },
        { VolumeUnit.Quart, 0.946353 }
    };

    public bool CanConvert(string sourceUnit, string targetUnit)
    {
        return Enum.TryParse<VolumeUnit>(sourceUnit, true, out _) &&
               Enum.TryParse<VolumeUnit>(targetUnit, true, out _);
    }

    public ConversionResult Convert(ConversionRequest request)
    {
        if (!Enum.TryParse<VolumeUnit>(request.SourceUnit, true, out var sourceUnit))
        {
            throw new InvalidConversionInputException($"Invalid source volume unit: {request.SourceUnit}");
        }

        if (!Enum.TryParse<VolumeUnit>(request.TargetUnit, true, out var targetUnit))
        {
            throw new InvalidConversionInputException($"Invalid target volume unit: {request.TargetUnit}");
        }

        var valueInLiters = request.Value * _toLiterConversionFactors[sourceUnit];
        var convertedValue = valueInLiters / _toLiterConversionFactors[targetUnit];

        return new ConversionResult
        {
            SourceValue = request.Value,
            SourceUnit = sourceUnit.ToString(),
            TargetValue = Math.Round(convertedValue, 6),
            TargetUnit = targetUnit.ToString(),
            FormattedResult = $"{request.Value} {sourceUnit} = {Math.Round(convertedValue, 6)} {targetUnit}"
        };
    }
}
```

### Step 3: Register in Dependency Injection

**File:** `UnitConversion.Api/Program.cs`

Add this line with the other strategy registrations:

```csharp
builder.Services.AddScoped<IConversionStrategy, VolumeConversionStrategy>();
```

### Step 4: Update Supported Units

**File:** `UnitConversion.Core/Services/ConversionService.cs`

Update the `GetSupportedUnitsAsync()` method:

```csharp
public Task<Dictionary<string, List<string>>> GetSupportedUnitsAsync()
{
    var supportedUnits = new Dictionary<string, List<string>>
    {
        { "Length", Enum.GetNames(typeof(LengthUnit)).ToList() },
        { "Temperature", Enum.GetNames(typeof(TemperatureUnit)).ToList() },
        { "Weight", Enum.GetNames(typeof(WeightUnit)).ToList() },
        { "Volume", Enum.GetNames(typeof(VolumeUnit)).ToList() }  // Add this line
    };

    return Task.FromResult(supportedUnits);
}
```

### Step 5: Update UnitType Enum (if adding new category)

**File:** `UnitConversion.Core/Enums/UnitType.cs`

```csharp
public enum UnitType
{
    Length = 1,
    Temperature = 2,
    Weight = 3,
    Volume = 4  // Add this
}
```

### Step 6: Update Validator

**File:** `UnitConversion.Api/Validators/ConversionRequestValidator.cs`

Update the `BeAValidUnit` method:

```csharp
private bool BeAValidUnit(string unit)
{
    if (string.IsNullOrWhiteSpace(unit))
        return false;

    return Enum.TryParse<LengthUnit>(unit, true, out _) ||
           Enum.TryParse<TemperatureUnit>(unit, true, out _) ||
           Enum.TryParse<WeightUnit>(unit, true, out _) ||
           Enum.TryParse<VolumeUnit>(unit, true, out _);  // Add this
}
```

### Step 7: Test Your Changes

1. Build the solution
2. Run the API
3. Test via Swagger UI
4. Verify new units appear in `/api/conversions/supported-units`
5. Test conversions between the new units

---

## Testing Requirements

### Unit Tests (Required)

Every new strategy must have unit tests:

```csharp
public class VolumeConversionStrategyTests
{
    private readonly VolumeConversionStrategy _strategy;

    public VolumeConversionStrategyTests()
    {
        _strategy = new VolumeConversionStrategy();
    }

    [Theory]
    [InlineData(1, "Liter", "Gallon", 0.264172)]
    [InlineData(1, "Gallon", "Liter", 3.78541)]
    public void Convert_ValidVolumeUnits_ReturnsCorrectValue(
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
        Assert.Equal(expected, result.TargetValue, 5);
    }
}
```

### Manual Testing (Required)

Test via Swagger UI before submitting PR.

---

## Pull Request Process

### Before Submitting

- [ ] Code builds without errors
- [ ] Code follows established patterns and conventions
- [ ] XML documentation added for public APIs
- [ ] Manual testing completed
- [ ] No unused using statements
- [ ] No commented-out code

### PR Description Template

```markdown
## Description
Brief description of what this PR does.

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Changes Made
- Added VolumeConversionStrategy
- Updated validator to recognize volume units
- Added volume units to supported units list

## Testing
- [x] Manual testing via Swagger UI
- [x] Tested all volume conversions
- [x] Verified supported units endpoint

## Screenshots (if applicable)
![Swagger UI showing new endpoints]

## Checklist
- [x] Code builds successfully
- [x] Follows coding standards
- [x] Documentation updated
- [x] Self-reviewed the code
```

### Review Process

1. At least one team member must review
2. All comments must be addressed
3. CI/CD build must pass (if configured)
4. Approval required before merge

---

## Branching Strategy

### Branch Types

- `main`: Production-ready code
- `develop`: Integration branch for features
- `feature/*`: New features
- `bugfix/*`: Bug fixes
- `hotfix/*`: Urgent production fixes

### Naming Convention

```
feature/add-volume-conversion
bugfix/fix-temperature-rounding
hotfix/fix-critical-validation-error
docs/update-architecture-guide
```

### Workflow

```
main
  ??? develop
        ??? feature/your-feature
        ??? feature/another-feature
        ??? bugfix/some-bug
```

**Process:**
1. Create feature branch from `develop`
2. Make changes and commit
3. Create PR to merge into `develop`
4. After review and approval, merge to `develop`
5. Periodically, merge `develop` into `main` for releases

---

## Questions?

If you have questions about contributing, please:
- Check the README.md and ARCHITECTURE.md documentation
- Ask in team chat or create an issue
- Contact the project maintainers

---

Thank you for contributing to the Unit Conversion API! ??
