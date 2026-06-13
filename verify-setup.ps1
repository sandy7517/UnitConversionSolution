# Unit Conversion API - Setup Verification Script
# Run this script to verify your development environment is ready

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Unit Conversion API - Setup Verification" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Check .NET SDK
Write-Host "Checking .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "? .NET SDK installed: $dotnetVersion" -ForegroundColor Green

    if ($dotnetVersion -like "8.*") {
        Write-Host "? .NET 8 detected - Perfect!" -ForegroundColor Green
    } elseif ($dotnetVersion -like "9.*" -or $dotnetVersion -like "7.*" -or $dotnetVersion -like "6.*") {
        Write-Host "? .NET $dotnetVersion detected - Should work, but .NET 8 is recommended" -ForegroundColor Yellow
    } else {
        Write-Host "? Incompatible .NET version. Please install .NET 8" -ForegroundColor Red
    }
} catch {
    Write-Host "? .NET SDK not found. Please install .NET 8 SDK" -ForegroundColor Red
    Write-Host "  Download from: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Yellow
}
Write-Host ""

# Check if solution exists
Write-Host "Checking solution files..." -ForegroundColor Yellow
if (Test-Path "UnitConversion.Core\UnitConversion.Core.csproj") {
    Write-Host "? UnitConversion.Core project found" -ForegroundColor Green
} else {
    Write-Host "? UnitConversion.Core project not found" -ForegroundColor Red
}

if (Test-Path "UnitConversion.Api\UnitConversion.Api.csproj") {
    Write-Host "? UnitConversion.Api project found" -ForegroundColor Green
} else {
    Write-Host "? UnitConversion.Api project not found" -ForegroundColor Red
}
Write-Host ""

# Check HTTPS certificate
Write-Host "Checking HTTPS certificate..." -ForegroundColor Yellow
try {
    $certCheck = dotnet dev-certs https --check --trust 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "? HTTPS certificate is trusted" -ForegroundColor Green
    } else {
        Write-Host "? HTTPS certificate may not be trusted" -ForegroundColor Yellow
        Write-Host "  Run: dotnet dev-certs https --trust" -ForegroundColor Yellow
    }
} catch {
    Write-Host "? Could not verify certificate status" -ForegroundColor Yellow
}
Write-Host ""

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
try {
    dotnet restore --verbosity quiet
    Write-Host "? NuGet packages restored successfully" -ForegroundColor Green
} catch {
    Write-Host "? Failed to restore NuGet packages" -ForegroundColor Red
}
Write-Host ""

# Build solution
Write-Host "Building solution..." -ForegroundColor Yellow
try {
    $buildOutput = dotnet build --verbosity quiet 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "? Solution built successfully" -ForegroundColor Green
    } else {
        Write-Host "? Build failed" -ForegroundColor Red
        Write-Host $buildOutput -ForegroundColor Red
    }
} catch {
    Write-Host "? Build failed with exception" -ForegroundColor Red
}
Write-Host ""

# Check port availability
Write-Host "Checking port availability..." -ForegroundColor Yellow
$ports = @(5000, 5001)
foreach ($port in $ports) {
    $tcpConnection = Get-NetTCPConnection -LocalPort $port -ErrorAction SilentlyContinue
    if ($tcpConnection) {
        Write-Host "? Port $port is already in use" -ForegroundColor Yellow
        Write-Host "  You may need to use a different port or stop the other application" -ForegroundColor Yellow
    } else {
        Write-Host "? Port $port is available" -ForegroundColor Green
    }
}
Write-Host ""

# Check Docker (optional)
Write-Host "Checking Docker (optional)..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "? Docker is installed: $dockerVersion" -ForegroundColor Green
        Write-Host "  You can run: docker-compose up -d" -ForegroundColor Cyan
    } else {
        Write-Host "? Docker not found (optional - not required for development)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "? Docker not found (optional - not required for development)" -ForegroundColor Yellow
}
Write-Host ""

# Summary
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Setup Verification Complete!" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. cd UnitConversion.Api" -ForegroundColor White
Write-Host "2. dotnet run" -ForegroundColor White
Write-Host "3. Open https://localhost:5001 in your browser" -ForegroundColor White
Write-Host ""
Write-Host "Alternative (Visual Studio):" -ForegroundColor Yellow
Write-Host "1. Open the .sln file in Visual Studio 2022" -ForegroundColor White
Write-Host "2. Press F5 to run" -ForegroundColor White
Write-Host ""
Write-Host "Documentation:" -ForegroundColor Yellow
Write-Host "- README.md - Main documentation" -ForegroundColor White
Write-Host "- GETTING_STARTED.md - Quick start guide" -ForegroundColor White
Write-Host "- ONBOARDING.md - New developer guide" -ForegroundColor White
Write-Host "- INDEX.md - Documentation index" -ForegroundColor White
Write-Host ""
Write-Host "Happy Coding! ??" -ForegroundColor Green
