# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files first for efficient Docker layer caching
COPY ["api/api.csproj", "api/"]
COPY ["domain/domain.csproj", "domain/"]
COPY ["infrastructure/infrastructure.csproj", "infrastructure/"]

# Restore dependencies
RUN dotnet restore "api/api.csproj"

# Copy the remaining source code
COPY . .

# Publish API
WORKDIR /src/api

RUN dotnet publish "api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false


# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=10000

EXPOSE 10000

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "api.dll"]
