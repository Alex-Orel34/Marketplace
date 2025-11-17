# Скрипт для подготовки NuGet пакетов из Shared библиотек

Write-Host "Подготовка NuGet пакетов..." -ForegroundColor Green

$sharedProjects = @(
    "SharedModels",
    "SharedContracts"
)

foreach ($project in $sharedProjects) {
    $projectPath = Join-Path $PSScriptRoot "..\src\Shared\$project\$project.csproj"
    
    if (Test-Path $projectPath) {
        Write-Host "Сборка $project..." -ForegroundColor Yellow
        $projectDir = Split-Path $projectPath -Parent
        Push-Location $projectDir
        dotnet pack -c Release
        Pop-Location
        Write-Host "$project собран!" -ForegroundColor Green
    }
}

Write-Host "Все пакеты подготовлены!" -ForegroundColor Green

