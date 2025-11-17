@echo off
echo Запуск всех микросервисов...

start "AuthService" powershell -NoExit -Command "cd src\Services\AuthService; dotnet run"
timeout /t 2 /nobreak >nul

start "ProductService" powershell -NoExit -Command "cd src\Services\ProductService; dotnet run"
timeout /t 2 /nobreak >nul

start "CartService" powershell -NoExit -Command "cd src\Services\CartService; dotnet run"
timeout /t 2 /nobreak >nul

start "OrderService" powershell -NoExit -Command "cd src\Services\OrderService; dotnet run"
timeout /t 2 /nobreak >nul

start "PaymentService" powershell -NoExit -Command "cd src\Services\PaymentService; dotnet run"
timeout /t 2 /nobreak >nul

start "NotificationService" powershell -NoExit -Command "cd src\Services\NotificationService; dotnet run"
timeout /t 2 /nobreak >nul

start "AdminService" powershell -NoExit -Command "cd src\Services\AdminService; dotnet run"
timeout /t 2 /nobreak >nul

start "ApiGateway" powershell -NoExit -Command "cd src\Services\ApiGateway; dotnet run"
timeout /t 2 /nobreak >nul

echo Все сервисы запущены!
pause

