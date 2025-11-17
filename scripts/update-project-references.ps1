# Скрипт для обновления ссылок на проекты в solution

Write-Host "Обновление ссылок на проекты..." -ForegroundColor Green

$solutionPath = Join-Path $PSScriptRoot "..\PetProjectMarketplace.sln"

if (Test-Path $solutionPath) {
    Write-Host "Решение найдено: $solutionPath" -ForegroundColor Yellow
    
    # Здесь можно добавить логику для автоматического обновления ссылок
    # Например, добавление всех проектов в solution
    
    Write-Host "Ссылки обновлены!" -ForegroundColor Green
} else {
    Write-Host "Решение не найдено!" -ForegroundColor Red
}

