FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["TradeRiskAPI.sln", "."]
COPY ["src/TradeRiskAPI.Domain/TradeRiskAPI.Domain.csproj", "src/TradeRiskAPI.Domain/"]
COPY ["src/TradeRiskAPI.Application/TradeRiskAPI.Application.csproj", "src/TradeRiskAPI.Application/"]
COPY ["src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj", "src/TradeRiskAPI.Web/"]

# Restore dependencies
RUN dotnet restore "TradeRiskAPI.sln"

# Copy source code
COPY . .

# Build the application
RUN dotnet build "TradeRiskAPI.sln" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "src/TradeRiskAPI.Web/TradeRiskAPI.Web.csproj" -c Release -o /app/publish

# Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=publish /app/publish .

# Create logs directory
RUN mkdir -p /app/logs

# Expose port
EXPOSE 80
EXPOSE 443

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost/api/trades/health || exit 1

ENTRYPOINT ["dotnet", "TradeRiskAPI.Web.dll"]
