@echo off
echo.
echo =======================================
echo    SISTEMA DE FACTURACION - INICIANDO
echo =======================================
echo.

echo [1/3] Iniciando servidor web...
start "FacturacionWEB" dotnet run --urls "http://localhost:5000;http://0.0.0.0:5000"

echo [2/3] Esperando 10 segundos...
timeout /t 10 /nobreak > nul

echo [3/3] Iniciando ngrok para compartir...
start "Ngrok" "C:\ngrok\ngrok.exe" http 5000 --host-header="localhost:5000"

echo.
echo ✅ SERVIDOR INICIADO CORRECTAMENTE
echo.
echo 🌐 URL Local: http://localhost:5000
echo 📢 Ngrok iniciado - Mira la otra ventana para URL publica
echo.
echo ⚠ Presiona ENTER para abrir navegador...
pause > nul

start http://localhost:5000
echo.
echo Presiona ENTER para salir...
pause > nul