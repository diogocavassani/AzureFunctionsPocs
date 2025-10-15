@echo off
echo ========================================
echo Teste da Prova de Conceito - Durable Functions
echo ========================================
echo.

echo 1. Iniciando servicos Docker...
docker-compose up -d

echo.
echo Aguardando servicos ficarem prontos...
timeout /t 10 /nobreak

echo.
echo 2. Executando migracoes...
cd CrudFunction
dotnet ef database update

echo.
echo 3. Iniciando aplicacao...
echo A aplicacao sera iniciada em background.
echo Use Ctrl+C para parar quando terminar o teste.
echo.

start /b dotnet run

echo.
echo Aguardando aplicacao inicializar...
timeout /t 15 /nobreak

echo.
echo 4. Testando orquestracao...
echo Fazendo requisicao POST para iniciar processamento...

curl -X POST http://localhost:7071/api/start-products-processing -H "Content-Type: application/json"

echo.
echo.
echo ========================================
echo Teste concluido!
echo.
echo Para verificar o status da orquestracao:
echo 1. Copie o instanceId da resposta acima
echo 2. Execute: curl -X GET http://localhost:7071/api/orchestration-status/{instanceId}
echo.
echo Para parar todos os servicos:
echo docker-compose down
echo ========================================

pause
