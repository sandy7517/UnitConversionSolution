# ?? Quick Start - Unit Conversion API

## ? Setup Complete!

Your development environment is now ready to use. The HTTPS certificate has been trusted.

---

## ?? Running the Application

### Option 1: Using .NET CLI (Recommended)

```powershell
# Navigate to the API project
cd UnitConversion.Api

# Run the application
dotnet run
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Option 2: Using Visual Studio

1. Open `UnitConversionSolution.sln` in Visual Studio 2022
2. Set `UnitConversion.Api` as the startup project (right-click ? Set as Startup Project)
3. Press `F5` or click the "Run" button
4. Swagger UI will open automatically

---

## ?? Access the API

Once running, access these URLs:

- **Swagger UI (Interactive Docs)**: https://localhost:5001
- **Health Check**: https://localhost:5001/api/conversions/health
- **Supported Units**: https://localhost:5001/api/conversions/supported-units

---

## ?? Test Your First Conversion

### Using Swagger UI (Easiest)

1. Open https://localhost:5001 in your browser
2. Click on `POST /api/conversions`
3. Click "Try it out"
4. Enter this request:
   ```json
   {
     "value": 100,
     "sourceUnit": "Meter",
     "targetUnit": "Foot"
   }
   ```
5. Click "Execute"
6. View the response!

### Using PowerShell

```powershell
$body = @{
    value = 100
    sourceUnit = "Meter"
    targetUnit = "Foot"
} | ConvertTo-Json

Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body
```

### Using cURL

```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d "{\"value\": 100, \"sourceUnit\": \"Meter\", \"targetUnit\": \"Foot\"}"
```

---

## ?? Supported Conversions

### Length
- Meter, Foot, Inch, Kilometer

### Temperature
- Celsius, Fahrenheit, Kelvin

### Weight
- Kilogram, Pound, Ounce

---

## ?? Running with Docker (Optional)

If you have Docker Desktop installed:

```powershell
# Build and run
docker-compose up -d

# Access at: http://localhost:8080/api/conversions
```

---

## ?? Next Steps

1. **Explore the API**: Test all endpoints via Swagger UI
2. **Read the Docs**: Check out [README.md](README.md) for full documentation
3. **Understand Architecture**: Review [ARCHITECTURE.md](ARCHITECTURE.md)
4. **Start Contributing**: See [CONTRIBUTING.md](CONTRIBUTING.md)
5. **New to the project?**: Read [ONBOARDING.md](ONBOARDING.md)

---

## ??? Useful Commands

```powershell
# Build the solution
dotnet build

# Run tests (when available)
dotnet test

# Clean build artifacts
dotnet clean

# Restore NuGet packages
dotnet restore

# Run with hot reload (code changes apply automatically)
dotnet watch run

# Run on different port
dotnet run --urls "https://localhost:6001;http://localhost:6000"
```

---

## ?? Troubleshooting

### Port Already in Use
```powershell
# Use a different port
cd UnitConversion.Api
dotnet run --urls "https://localhost:6001"
```

### Certificate Issues
```powershell
# Re-trust the certificate
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### Build Errors
```powershell
# Clean and rebuild
dotnet clean
dotnet restore
dotnet build
```

---

## ?? Need Help?

- **Documentation Index**: See [INDEX.md](INDEX.md)
- **Quick Reference**: See [QUICK_REFERENCE.md](QUICK_REFERENCE.md)
- **API Examples**: See [API_EXAMPLES.md](API_EXAMPLES.md)

---

## ? Verification Checklist

- [x] .NET 8 SDK installed
- [x] HTTPS certificate trusted
- [x] Solution builds successfully
- [x] Ready to run!

---

**Your workspace path:** `C:\Users\sandip.sarode\source\repos\UnitConversionSolution\`

**Happy Coding! ??**

---

## ?? Quick Test Commands

**Test Meter to Foot:**
```powershell
$body = @{ value = 10; sourceUnit = "Meter"; targetUnit = "Foot" } | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" -Method Post -ContentType "application/json" -Body $body
```

**Test Celsius to Fahrenheit:**
```powershell
$body = @{ value = 0; sourceUnit = "Celsius"; targetUnit = "Fahrenheit" } | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" -Method Post -ContentType "application/json" -Body $body
```

**Test Kilogram to Pound:**
```powershell
$body = @{ value = 70; sourceUnit = "Kilogram"; targetUnit = "Pound" } | ConvertTo-Json
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" -Method Post -ContentType "application/json" -Body $body
```

**Get Supported Units:**
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions/supported-units" -Method Get
```

**Health Check:**
```powershell
Invoke-RestMethod -Uri "https://localhost:5001/api/conversions/health" -Method Get
```
