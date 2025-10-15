using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using System.Net;

namespace CrudFunction.Functions
{
    public class StartProductsProcessing(ILogger<StartProductsProcessing> logger)
    {
        [Function(nameof(StartProductsProcessing))]
        public async Task<HttpResponseData> StartOrchestration(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "start-products-processing")] HttpRequestData req,
            [DurableClient] DurableTaskClient client)
        {
            logger.LogInformation("Iniciando orquestração de processamento de produtos");

            try
            {
                // Iniciar a orquestração
                var instanceId = await client.ScheduleNewOrchestrationInstanceAsync(
                    nameof(ProcessProductsOrchestrator));

                logger.LogInformation($"Orquestração iniciada com ID: {instanceId}");

                // Retornar resposta com informações da orquestração
                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                
                var result = new
                {
                    message = "Orquestração de processamento de produtos iniciada",
                    instanceId = instanceId,
                    statusQueryGetUri = client.CreateCheckStatusResponse(req, instanceId).Headers.GetValues("Location").FirstOrDefault()
                };

                await response.WriteStringAsync(System.Text.Json.JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                logger.LogError($"Erro ao iniciar orquestração: {ex.Message}");
                
                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                errorResponse.Headers.Add("Content-Type", "application/json");
                
                var errorResult = new
                {
                    error = "Erro ao iniciar orquestração",
                    message = ex.Message
                };

                await errorResponse.WriteStringAsync(System.Text.Json.JsonSerializer.Serialize(errorResult));
                return errorResponse;
            }
        }
    }
}
