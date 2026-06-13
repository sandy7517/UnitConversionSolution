# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["UnitConversion.Api/UnitConversion.Api.csproj", "UnitConversion.Api/"]
COPY ["UnitConversion.Core/UnitConversion.Core.csproj", "UnitConversion.Core/"]

# Restore dependencies
RUN dotnet restore "UnitConversion.Api/UnitConversion.Api.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/UnitConversion.Api"
RUN dotnet build "UnitConversion.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "UnitConversion.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create non-root user for security
RUN adduser --disabled-password --gecos '' apiuser && chown -R apiuser /app
USER apiuser

# Copy published application
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl --fail http://localhost:8080/api/conversions/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "UnitConversion.Api.dll"]
