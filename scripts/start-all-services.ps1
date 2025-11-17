# Скрипт для запуска всех микросервисов

Write-Host "Запуск всех микросервисов..." -ForegroundColor Green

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

$jobs = @()

foreach ($service in $services) {
    $servicePath = Join-Path $PSScriptRoot "..\src\Services\$service"
    
    if (Test-Path $servicePath) {
        Write-Host "Запуск $service..." -ForegroundColor Yellow
        $job = Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$servicePath'; dotnet run" -PassThru
        $jobs += $job
        Start-Sleep -Seconds 2
    } else {
        Write-Host "Сервис $service не найден!" -ForegroundColor Red
    }
}

Write-Host "Все сервисы запущены. Нажмите любую клавишу для остановки..." -ForegroundColor Green
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

# Остановка всех процессов
foreach ($job in $jobs) {
    if (-not $job.HasExited) {
        Stop-Process -Id $job.Id -Force
    }
}

Write-Host "Все сервисы остановлены." -ForegroundColor Green

