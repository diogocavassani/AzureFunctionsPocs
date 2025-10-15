using CrudFunction.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CrudFunction.Functions
{
    public class ProcessTestePoisonQueue(ILogger<ProcessTestePoisonQueue> logger)
    {
        [Function(nameof(ProcessTestePoisonQueue))]
        public async Task Run([QueueTrigger("teste-poison", Connection = "StorageConnection")] string message)
        {
            try
            {
                logger.LogInformation("Processando mensagem da fila teste-poison");

                var errorMessage = JsonSerializer.Deserialize<ErrorMessage>(message);
                if (errorMessage != null)
                {
                    logger.LogError("=== ERRO CAPTURADO PELO MIDDLEWARE ===");
                    logger.LogError("Function: {FunctionName}", errorMessage.FunctionName);
                    logger.LogError("Method: {MethodName}", errorMessage.MethodName);
                    logger.LogError("Error Type: {ErrorType}", errorMessage.ErrorType);
                    logger.LogError("Error Message: {ErrorMessages}", errorMessage.ErrorMessages);
                    logger.LogError("Timestamp: {Timestamp}", errorMessage.Timestamp);
                    logger.LogError("Correlation ID: {CorrelationId}", errorMessage.CorrelationId);
                    logger.LogError("Input: {Input}", JsonSerializer.Serialize(errorMessage.Input, new JsonSerializerOptions { WriteIndented = true }));
                    logger.LogError("=== FIM DO ERRO ===");

                    // Aqui você pode adicionar lógica para:
                    // - Enviar notificação por email/Slack
                    // - Salvar em banco de dados para análise
                    // - Integrar com sistemas de monitoramento
                    // - Tentar reprocessar se aplicável
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao processar mensagem da fila teste-poison: {Message}", message);
                throw;
            }
        }
    }
}
