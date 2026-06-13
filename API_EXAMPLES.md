# API Usage Examples

This document provides comprehensive examples for using the Unit Conversion API.

## Base URL

- **Development**: `https://localhost:5001` or `http://localhost:5000`
- **Production**: Update with your production URL

## Authentication

Currently, the API does not require authentication. For production deployments, consider implementing API key authentication or OAuth 2.0.

## Endpoints

### 1. Convert Units

Converts a value from one unit to another within the same category.

**Endpoint**: `POST /api/conversions`

**Request Headers**:
```
Content-Type: application/json
```

**Request Body Schema**:
```json
{
  "value": number (required),
  "sourceUnit": string (required),
  "targetUnit": string (required)
}
```

#### Length Conversion Examples

**Meters to Feet**:
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 10,
    "sourceUnit": "Meter",
    "targetUnit": "Foot"
  }'
```

Response:
```json
{
  "sourceValue": 10,
  "sourceUnit": "Meter",
  "targetValue": 32.808399,
  "targetUnit": "Foot",
  "formattedResult": "10 Meter = 32.808399 Foot"
}
```

**Kilometers to Inches**:
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 1,
    "sourceUnit": "Kilometer",
    "targetUnit": "Inch"
  }'
```

Response:
```json
{
  "sourceValue": 1,
  "sourceUnit": "Kilometer",
  "targetValue": 39370.078740,
  "targetUnit": "Inch",
  "formattedResult": "1 Kilometer = 39370.07874 Inch"
}
```

#### Temperature Conversion Examples

**Celsius to Fahrenheit**:
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 25,
    "sourceUnit": "Celsius",
    "targetUnit": "Fahrenheit"
  }'
```

Response:
```json
{
  "sourceValue": 25,
  "sourceUnit": "Celsius",
  "targetValue": 77,
  "targetUnit": "Fahrenheit",
  "formattedResult": "25 Celsius = 77 Fahrenheit"
}
```

**Fahrenheit to Kelvin**:
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 32,
    "sourceUnit": "Fahrenheit",
    "targetUnit": "Kelvin"
  }'
```

Response:
```json
{
  "sourceValue": 32,
  "sourceUnit": "Fahrenheit",
  "targetValue": 273.15,
  "targetUnit": "Kelvin",
  "formattedResult": "32 Fahrenheit = 273.15 Kelvin"
}
```

#### Weight Conversion Examples

**Kilograms to Pounds**:
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 70,
    "sourceUnit": "Kilogram",
    "targetUnit": "Pound"
  }'
```

Response:
```json
{
  "sourceValue": 70,
  "sourceUnit": "Kilogram",
  "targetValue": 154.323584,
  "targetUnit": "Pound",
  "formattedResult": "70 Kilogram = 154.323584 Pound"
}
```

**Pounds to Ounces**:
```bash
curl -X POST "https://localhost:5001/api/conversions" \
  -H "Content-Type: application/json" \
  -d '{
    "value": 2,
    "sourceUnit": "Pound",
    "targetUnit": "Ounce"
  }'
```

Response:
```json
{
  "sourceValue": 2,
  "sourceUnit": "Pound",
  "targetValue": 32.000007,
  "targetUnit": "Ounce",
  "formattedResult": "2 Pound = 32.000007 Ounce"
}
```

### 2. Get Supported Units

Returns all supported units grouped by category.

**Endpoint**: `GET /api/conversions/supported-units`

**Example**:
```bash
curl -X GET "https://localhost:5001/api/conversions/supported-units"
```

Response:
```json
{
  "Length": [
    "Meter",
    "Foot",
    "Inch",
    "Kilometer"
  ],
  "Temperature": [
    "Celsius",
    "Fahrenheit",
    "Kelvin"
  ],
  "Weight": [
    "Kilogram",
    "Pound",
    "Ounce"
  ]
}
```

### 3. Health Check

Checks if the API is running and healthy.

**Endpoint**: `GET /api/conversions/health`

**Example**:
```bash
curl -X GET "https://localhost:5001/api/conversions/health"
```

Response:
```json
{
  "status": "Healthy",
  "timestamp": "2024-01-15T10:30:00.000Z",
  "version": "1.0.0"
}
```

## Error Responses

The API returns RFC 7807 Problem Details for all errors.

### Validation Error

**Request**:
```json
{
  "value": 100,
  "sourceUnit": "",
  "targetUnit": "Foot"
}
```

**Response** (400 Bad Request):
```json
{
  "status": 400,
  "title": "Validation Error",
  "detail": "One or more validation errors occurred.",
  "instance": "/api/conversions",
  "errors": [
    {
      "property": "SourceUnit",
      "error": "Source unit is required."
    }
  ]
}
```

### Unsupported Conversion

**Request**:
```json
{
  "value": 100,
  "sourceUnit": "Meter",
  "targetUnit": "Celsius"
}
```

**Response** (400 Bad Request):
```json
{
  "status": 400,
  "title": "Unsupported Conversion",
  "detail": "No conversion strategy found for converting from 'Meter' to 'Celsius'. Please ensure both units are valid and belong to the same category.",
  "instance": "/api/conversions",
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "sourceUnit": "Meter",
  "targetUnit": "Celsius"
}
```

### Invalid Unit

**Request**:
```json
{
  "value": 100,
  "sourceUnit": "InvalidUnit",
  "targetUnit": "Meter"
}
```

**Response** (400 Bad Request):
```json
{
  "status": 400,
  "title": "Validation Error",
  "detail": "One or more validation errors occurred.",
  "instance": "/api/conversions",
  "errors": [
    {
      "property": "SourceUnit",
      "error": "Source unit must be a valid unit name (e.g., Meter, Celsius, Kilogram)."
    }
  ]
}
```

## PowerShell Examples

### Single Conversion
```powershell
$headers = @{
    "Content-Type" = "application/json"
}

$body = @{
    value = 100
    sourceUnit = "Celsius"
    targetUnit = "Fahrenheit"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "https://localhost:5001/api/conversions" `
    -Method Post `
    -Headers $headers `
    -Body $body

Write-Host $response.formattedResult
```

### Get Supported Units
```powershell
$response = Invoke-RestMethod -Uri "https://localhost:5001/api/conversions/supported-units" `
    -Method Get

$response | ConvertTo-Json -Depth 3
```

## JavaScript/TypeScript Examples

### Using Fetch API
```javascript
async function convertUnits(value, sourceUnit, targetUnit) {
  try {
    const response = await fetch('https://localhost:5001/api/conversions', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        value: value,
        sourceUnit: sourceUnit,
        targetUnit: targetUnit,
      }),
    });

    if (!response.ok) {
      const error = await response.json();
      throw new Error(error.detail || 'Conversion failed');
    }

    const result = await response.json();
    console.log(result.formattedResult);
    return result;
  } catch (error) {
    console.error('Error:', error.message);
  }
}

// Usage
convertUnits(10, 'Meter', 'Foot');
```

### Using Axios
```javascript
const axios = require('axios');

async function convertUnits(value, sourceUnit, targetUnit) {
  try {
    const response = await axios.post('https://localhost:5001/api/conversions', {
      value: value,
      sourceUnit: sourceUnit,
      targetUnit: targetUnit,
    });

    console.log(response.data.formattedResult);
    return response.data;
  } catch (error) {
    if (error.response) {
      console.error('Error:', error.response.data.detail);
    } else {
      console.error('Error:', error.message);
    }
  }
}

// Usage
convertUnits(100, 'Kilogram', 'Pound');
```

## Python Examples

### Using requests library
```python
import requests
import json

def convert_units(value, source_unit, target_unit):
    url = "https://localhost:5001/api/conversions"
    headers = {"Content-Type": "application/json"}
    payload = {
        "value": value,
        "sourceUnit": source_unit,
        "targetUnit": target_unit
    }

    try:
        response = requests.post(url, headers=headers, json=payload, verify=False)
        response.raise_for_status()
        result = response.json()
        print(result["formattedResult"])
        return result
    except requests.exceptions.HTTPError as err:
        error_detail = err.response.json()
        print(f"Error: {error_detail.get('detail', 'Unknown error')}")
    except Exception as err:
        print(f"Error: {err}")

# Usage
convert_units(25, "Celsius", "Fahrenheit")
```

## C# Client Example

```csharp
using System.Net.Http.Json;

public class ConversionRequest
{
    public double Value { get; set; }
    public string SourceUnit { get; set; }
    public string TargetUnit { get; set; }
}

public class ConversionResult
{
    public double SourceValue { get; set; }
    public string SourceUnit { get; set; }
    public double TargetValue { get; set; }
    public string TargetUnit { get; set; }
    public string FormattedResult { get; set; }
}

public class UnitConversionClient
{
    private readonly HttpClient _httpClient;

    public UnitConversionClient(string baseUrl)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public async Task<ConversionResult> ConvertAsync(double value, string sourceUnit, string targetUnit)
    {
        var request = new ConversionRequest
        {
            Value = value,
            SourceUnit = sourceUnit,
            TargetUnit = targetUnit
        };

        var response = await _httpClient.PostAsJsonAsync("/api/conversions", request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ConversionResult>();
    }
}

// Usage
var client = new UnitConversionClient("https://localhost:5001");
var result = await client.ConvertAsync(100, "Meter", "Foot");
Console.WriteLine(result.FormattedResult);
```

## Rate Limiting Recommendations

For production deployments, consider implementing:

- **Per-IP rate limiting**: 100 requests per minute
- **API key rate limiting**: 1000 requests per hour
- **Burst allowance**: 10 requests per second

## Best Practices

1. **Case Sensitivity**: Unit names are case-insensitive ("meter", "Meter", "METER" all work)
2. **Decimal Precision**: Results are rounded to 6 decimal places
3. **Error Handling**: Always handle 400 and 500 status codes
4. **Caching**: Consider caching frequently requested conversions on the client side
5. **Batch Processing**: For multiple conversions, make parallel requests (future: batch endpoint)

## Support

For additional examples or questions, refer to the Swagger UI documentation at the root URL when running in development mode.
