# ?? New Developer Onboarding Guide

Welcome to the Unit Conversion API project! This guide will help you get up and running quickly.

## ?? 15-Minute Quick Start

### Step 1: Prerequisites (2 minutes)

Ensure you have installed:
- [ ] [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [ ] Git
- [ ] Your favorite code editor (Visual Studio 2022, VS Code, or Rider)

**Verify installation:**
```bash
dotnet --version
# Should show: 8.0.x or higher
```

### Step 2: Get the Code (1 minute)

```bash
# Clone the repository
git clone <repository-url>
cd UnitConversionApi

# Restore dependencies
dotnet restore
```

### Step 3: Build & Run (2 minutes)

```bash
# Build the solution
dotnet build

# Navigate to API project
cd UnitConversion.Api

# Run the application
dotnet run
```

**Expected output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Step 4: Test the API (10 minutes)

1. **Open Swagger UI**
   - Navigate to: https://localhost:5001
   - You'll see the interactive API documentation

2. **Test Your First Conversion**
   - Click on `POST /api/conversions`
   - Click "Try it out"
   - Enter this request:
     ```json
     {
       "value": 100,
       "sourceUnit": "Meter",
       "targetUnit": "Foot"
     }
     ```
   - Click "Execute"
   - See the response:
     ```json
     {
       "sourceValue": 100,
       "sourceUnit": "Meter",
       "targetValue": 328.084,
       "targetUnit": "Foot",
       "formattedResult": "100 Meter = 328.084 Foot"
     }
     ```

3. **Test Other Endpoints**
   - Try `GET /api/conversions/supported-units`
   - Try `GET /api/conversions/health`
   - Try different unit conversions (Temperature, Weight)

**?? Congratulations! You just ran your first API call!**

---

## ?? Understanding the Project (30 minutes)

### Project Structure Overview

```
UnitConversionApi/
??? UnitConversion.Core/          # Business Logic (No dependencies on ASP.NET)
?   ??? Entities/                 # Data models
?   ??? Enums/                    # Unit definitions
?   ??? Interfaces/               # Contracts
?   ??? Services/                 # Business logic
?   ??? Strategies/               # Conversion algorithms
?   ??? Factories/                # Strategy selection
?   ??? Exceptions/               # Custom exceptions
?
??? UnitConversion.Api/           # Web API (ASP.NET Core)
    ??? Controllers/              # HTTP endpoints
    ??? Middleware/               # Error handling
    ??? Validators/               # Input validation
    ??? Program.cs                # Startup configuration
```

### Key Concepts

#### 1. Strategy Pattern (Most Important!)

Each unit category has its own conversion strategy:
- `LengthConversionStrategy` - Handles Meter, Foot, Inch, Kilometer
- `TemperatureConversionStrategy` - Handles Celsius, Fahrenheit, Kelvin
- `WeightConversionStrategy` - Handles Kilogram, Pound, Ounce

**Why?** To add new units, you just create a new strategy. No need to modify existing code!

#### 2. Factory Pattern

`ConversionStrategyFactory` picks the right strategy based on the units:
```csharp
Meter ? Foot? ? Use LengthConversionStrategy
Celsius ? Fahrenheit? ? Use TemperatureConversionStrategy
```

#### 3. Clean Architecture

- **Core**: Business rules (no web dependencies)
- **Api**: Web stuff (controllers, middleware)

This separation means you can test business logic without starting a web server!

### Code Flow Example

When you make a request to convert 100 Meters to Feet:

```
1. HTTP Request arrives at ConversionsController
   ?
2. FluentValidation checks the input
   ?
3. Controller calls ConversionService
   ?
4. Service asks Factory for the right strategy
   ?
5. Factory returns LengthConversionStrategy
   ?
6. Strategy performs the calculation
   ?
7. Result flows back to client
```

---

## ??? Common Development Tasks

### Task 1: Making a Code Change

Let's say you want to change the rounding precision from 6 to 4 decimals:

1. **Find the file**: `UnitConversion.Core/Strategies/LengthConversionStrategy.cs`

2. **Make the change**:
   ```csharp
   // Find this line (around line 48):
   TargetValue = Math.Round(convertedValue, 6),

   // Change to:
   TargetValue = Math.Round(convertedValue, 4),
   ```

3. **Test your change**:
   ```bash
   dotnet build
   dotnet run
   # Test via Swagger UI
   ```

### Task 2: Adding Debug Logging

Want to see more details in the console?

1. **Open**: `UnitConversion.Api/appsettings.json`

2. **Change**:
   ```json
   "LogLevel": {
     "Default": "Debug",  // Changed from "Information"
     "Microsoft.AspNetCore": "Warning",
     "UnitConversion": "Debug"  // Changed from "Information"
   }
   ```

3. **Restart** the application and see more detailed logs

### Task 3: Testing with cURL (Command Line)

```bash
# Windows PowerShell
$body = @{
    value = 25
    sourceUnit = "Celsius"
    targetUnit = "Fahrenheit"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body

# Linux/Mac
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{"value": 25, "sourceUnit": "Celsius", "targetUnit": "Fahrenheit"}'
```

---

## ?? Troubleshooting

### Issue: Port 5001 Already in Use

**Solution 1**: Stop other applications using that port

**Solution 2**: Change the port
```bash
dotnet run --urls "https://localhost:6001;http://localhost:6000"
```

### Issue: Build Errors After Pulling Latest Code

```bash
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

### Issue: Can't Access Swagger UI

1. Make sure the app is running (check console output)
2. Try HTTP instead: http://localhost:5000
3. Check your browser isn't blocking localhost

### Issue: "Trust the HTTPS certificate" Error

```bash
dotnet dev-certs https --trust
```

---

## ?? Next Steps - Dive Deeper

Now that you're up and running, explore these topics:

### Day 1-2: Understand the Architecture
- [ ] Read [README.md](README.md) - Project overview
- [ ] Read [ARCHITECTURE.md](ARCHITECTURE.md) - Deep dive
- [ ] Review the Strategy Pattern implementation
- [ ] Trace a request through the code

### Day 3-4: Learn the Codebase
- [ ] Read all strategy implementations
- [ ] Understand how Factory selects strategies
- [ ] Review the validation logic
- [ ] Examine error handling middleware

### Week 2: Make Contributions
- [ ] Read [CONTRIBUTING.md](CONTRIBUTING.md)
- [ ] Pick up a small task or bug
- [ ] Create a feature branch
- [ ] Make your changes
- [ ] Submit a Pull Request

### Week 3: Advanced Topics
- [ ] Add a new unit type (follow the guide)
- [ ] Write unit tests for your strategy
- [ ] Review deployment options
- [ ] Experiment with Docker

---

## ?? Pro Tips

### Use Hot Reload
```bash
# In .NET 6+, code changes apply automatically while running
dotnet watch run
```
Now you can edit code and see changes without restarting!

### Swagger Tips
- Click "Schemas" at the bottom to see all data models
- Use the "Try it out" button to test without writing code
- Export the OpenAPI spec for client generation

### Debugging in Visual Studio
1. Set breakpoints in your code (click left margin)
2. Press F5 to run in debug mode
3. Step through code with F10 (step over) and F11 (step into)

### VS Code Setup
1. Install C# extension
2. Press F5 to start debugging
3. Use the built-in terminal for commands

---

## ?? Learning Resources

### Project Documentation
1. **[INDEX.md](INDEX.md)** - Documentation index
2. **[README.md](README.md)** - Main docs
3. **[QUICK_REFERENCE.md](QUICK_REFERENCE.md)** - Quick lookups

### External Resources
- [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [ASP.NET Core Web API Tutorial](https://docs.microsoft.com/en-us/aspnet/core/tutorials/first-web-api)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Strategy Pattern](https://refactoring.guru/design-patterns/strategy)

---

## ? Onboarding Checklist

**Week 1:**
- [ ] Environment setup complete
- [ ] Successfully ran the API locally
- [ ] Tested all endpoints via Swagger
- [ ] Read README.md and ARCHITECTURE.md
- [ ] Understand the Strategy Pattern
- [ ] Made a small code change and tested it

**Week 2:**
- [ ] Read CONTRIBUTING.md
- [ ] Set up debugging in your IDE
- [ ] Traced a request through the entire codebase
- [ ] Understand the validation flow
- [ ] Understand the error handling flow

**Week 3:**
- [ ] Created a feature branch
- [ ] Made a contribution (bug fix or feature)
- [ ] Submitted a Pull Request
- [ ] Ran the application with Docker

**Month 1:**
- [ ] Added a new unit type end-to-end
- [ ] Wrote tests for your code
- [ ] Reviewed deployment documentation
- [ ] Comfortable with the entire codebase

---

## ?? Getting Help

**Stuck? Here's what to do:**

1. **Check the docs**
   - Search INDEX.md for your topic
   - Check QUICK_REFERENCE.md for common tasks

2. **Review examples**
   - Look at existing strategies as examples
   - Check API_EXAMPLES.md for usage patterns

3. **Ask the team**
   - Ask in team chat
   - Schedule a pairing session
   - Create an issue if it's a bug

4. **Debug systematically**
   - Check the console output for errors
   - Use breakpoints to step through code
   - Review the logs

---

## ?? Key Takeaways

After completing onboarding, you should understand:

? **Architecture**
- Clean Architecture separates business logic from infrastructure
- Core has no dependencies on ASP.NET

? **Patterns**
- Strategy Pattern makes adding units easy
- Factory Pattern selects the right strategy
- Dependency Injection wires everything together

? **Development Flow**
- Make changes in a feature branch
- Test locally with Swagger
- Submit a Pull Request
- Code review and merge

? **Production Readiness**
- Global error handling
- Input validation
- Comprehensive logging
- API documentation

---

## ?? You're Ready!

You now have everything you need to start contributing to the Unit Conversion API!

**Remember:**
- ?? Ask questions - no question is too small
- ?? Refer to the docs when you're stuck
- ?? Review existing code for patterns
- ?? Test your changes thoroughly
- ?? Help your teammates

**Welcome to the team! Happy coding! ??**

---

**Questions?** See [INDEX.md](INDEX.md) for links to all documentation.
