using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.DurableTask;
using Microsoft.DurableTask.Client;
using Microsoft.Extensions.Logging;
using System.Net;

namespace CrudFunction.Functions
{
    public class GetOrchestrationStatus(ILogger<GetOrchestrationStatus> logger)
    {
        [Function(nameof(GetOrchestrationStatus))]
        public async Task<HttpResponseData> GetStatus(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = "orchestration-status/{instanceId}")] HttpRequestData req,
            [DurableClient] DurableTaskClient client,
            string instanceId)
        {
            logger.LogInformation($"Consultando status da orquestração: {instanceId}");

            try
            {
                var status = await client.GetInstanceAsync(instanceId);

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");

                if (status == null)
                {
                    var notFoundResult = new
                    {
                        message = "Orquestração não encontrada",
                        instanceId = instanceId
                    };
                    await response.WriteStringAsync(System.Text.Json.JsonSerializer.Serialize(notFoundResult));
                    return response;
                }

                var result = new
                {
                    instanceId = status.InstanceId,
                    name = status.Name,
                    runtimeStatus = status.RuntimeStatus.ToString(),
                    createdTime = status.CreatedAt,
                    lastUpdatedTime = status.LastUpdatedAt,
                    input = status.SerializedInput,
                    output = status.SerializedOutput,
                    customStatus = status.SerializedCustomStatus
                };

                await response.WriteStringAsync(System.Text.Json.JsonSerializer.Serialize(result));
                return response;
            }
            catch (Exception ex)
            {
                logger.LogError($"Erro ao consultar status da orquestração: {ex.Message}");

                var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
                errorResponse.Headers.Add("Content-Type", "application/json");

                var errorResult = new
                {
                    error = "Erro ao consultar status da orquestração",
                    message = ex.Message
                };

                await errorResponse.WriteStringAsync(System.Text.Json.JsonSerializer.Serialize(errorResult));
                return errorResponse;
            }
        }
    }
}
