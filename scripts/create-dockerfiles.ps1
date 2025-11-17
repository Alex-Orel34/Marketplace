# Скрипт для создания Dockerfile для каждого сервиса

Write-Host "Создание Dockerfile для всех сервисов..." -ForegroundColor Green

$services = @(
    "AuthService",
    "ProductService",
    "CartService",
    "OrderService",
    "PaymentService",
    "NotificationService",
    "AdminService",
    "ApiGateway"
)

$dockerfileTemplate = @"
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/{SERVICE}/{SERVICE}.csproj", "src/Services/{SERVICE}/"]
RUN dotnet restore "src/Services/{SERVICE}/{SERVICE}.csproj"
COPY . .
WORKDIR "/src/src/Services/{SERVICE}"
RUN dotnet build "{SERVICE}.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "{SERVICE}.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "{SERVICE}.dll"]
"@

foreach ($service in $services) {
    $servicePath = Join-Path $PSScriptRoot "..\src\Services\$service"
    $dockerfilePath = Join-Path $servicePath "Dockerfile"
    
    if (Test-Path $servicePath) {
        $content = $dockerfileTemplate -replace "{SERVICE}", $service
        Set-Content -Path $dockerfilePath -Value $content
        Write-Host "Создан Dockerfile для $service" -ForegroundColor Yellow
    }
}

Write-Host "Все Dockerfile созданы!" -ForegroundColor Green

