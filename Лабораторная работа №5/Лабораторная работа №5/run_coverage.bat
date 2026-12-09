@echo off
chcp 65001 >nul
echo Запуск тестов и сбор покрытия кода...
dotnet test --collect:"XPlat Code Coverage"
if errorlevel 1 pause & exit /b 1

echo Генерация HTML-отчета...
reportgenerator -reports:"Лабораторная работа №5.Tests\TestResults\**\coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html
if errorlevel 1 (
    echo.
    echo Если reportgenerator не установлен, установите его командой:
    echo dotnet tool install -g dotnet-reportgenerator-globaltool
    pause
    exit /b 1
)

echo Готово! Открываем отчет coveragereport\index.html...
start "" "coveragereport\index.html"
