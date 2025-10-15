@echo off
echo ========================================
echo Teste Simples - Durable Functions
echo ========================================
echo.

echo 1. Parando containers existentes...
docker-compose down

echo.
echo 2. Iniciando apenas Redis e Azurite...
docker-compose up -d redis azurite

echo.
echo Aguardando servicos ficarem prontos...
timeout /t 5 /nobreak

echo.
echo 3. Verificando status dos containers...
docker-compose ps

echo.
echo ========================================
echo Servicos iniciados!
echo.
echo Agora execute manualmente:
echo 1. cd CrudFunction
echo 2. dotnet run
echo.
echo Em outro terminal, teste:
echo curl -X POST http://localhost:7071/api/start-products-processing
echo ========================================

pause

