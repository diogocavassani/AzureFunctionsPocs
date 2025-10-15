using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;
using System.Net;
using Azure.Storage.Queues;
using System.Text.Json;
using CrudFunction.Models;
using System.Reflection;
using CrudFunction.Services;

namespace CrudFunction.Middlewares
{
    public class ExceptionHandlingMiddleware : IFunctionsWorkerMiddleware
    {
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly QueueServiceClient _queueServiceClient;
        private readonly ErrorContextService _errorContextService;

        public ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger, QueueServiceClient queueServiceClient/*, ErrorContextService errorContextService*/)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _queueServiceClient = queueServiceClient ?? throw new ArgumentNullException(nameof(queueServiceClient));
            //_errorContextService = errorContextService ?? throw new ArgumentNullException(nameof(errorContextService));
        }

        public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing invocation");
                
                // Capturar informações da function e input
                var functionName = context.FunctionDefinition.Name;
                var methodName = context.FunctionDefinition.EntryPoint;
                //var input = await GetFunctionInput(context);
                context.BindingContext.BindingData.TryGetValue("data", out var input);
                // Criar mensagem de erro
                var errorMessage = new ErrorMessage
                {
                    FunctionName = functionName,
                    MethodName = methodName,
                    ErrorMessages = ex.Message,
                    ErrorType = ex.GetType().Name,
                    Input = input
                };

                // Enviar para a fila teste-poison
                await SendToPoisonQueue(errorMessage);
                
                // Limpar o contexto de erro após capturar a exceção
                //_errorContextService.RemoveInputData(context.InvocationId);
            }
        }

        private string GetMethodName(FunctionContext context)
        {
            try
            {
                // Para Azure Functions, identificar o método baseado no nome da função
                var functionName = context.FunctionDefinition.Name;
                
                // Mapear nomes de função para métodos específicos
                if (functionName.Contains("Activity"))
                {
                    return "Run";
                }
                
                if (functionName.Contains("Orchestrator"))
                {
                    return "RunOrchestrator";
                }
                
                if (functionName.Contains("Queue"))
                {
                    return "Run";
                }
                
                // Fallback padrão
                return "Run";
            }
            catch
            {
                return "Unknown";
            }
        }

        private async Task<object?> GetFunctionInput(FunctionContext context)
        {
            try
            {
                // Para HTTP requests
                var httpRequestData = await context.GetHttpRequestDataAsync();
                if (httpRequestData != null)
                {
                    var body = await httpRequestData.ReadAsStringAsync();
                    return new { Url = httpRequestData.Url.ToString(), Method = httpRequestData.Method, Body = body };
                }

                var functionName = context.FunctionDefinition.Name;
                var invocationId = context.InvocationId;
                
                // Tentar obter o input do ErrorContextService primeiro
                var inputFromContext = _errorContextService.GetInputData(invocationId);
                if (inputFromContext != null)
                {
                    _logger.LogInformation("Retrieved input from ErrorContextService for invocation: {InvocationId}", invocationId);
                    return inputFromContext;
                }
                
                // Tentar extrair informações do contexto usando reflexão como fallback
                var inputData = ExtractInputFromContext(context);
                
                if (inputData != null)
                {
                    return inputData;
                }
                
                // Fallback: informações básicas do contexto
                return new { 
                    FunctionName = functionName, 
                    InvocationId = invocationId,
                    TriggerType = functionName.Contains("Activity") ? "ActivityTrigger" : "Unknown"
                };
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not extract function input");
                return new { Error = "Could not extract input", Message = ex.Message };
            }
        }

        private object? ExtractInputFromContext(FunctionContext context)
        {
            try
            {
                // Tentar acessar informações internas do contexto através de reflexão
                var contextType = context.GetType();
                
                // Procurar por propriedades que possam conter o input
                var properties = contextType.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                
                foreach (var property in properties)
                {
                    if (property.Name.Contains("Input") || property.Name.Contains("Parameters"))
                    {
                        try
                        {
                            var value = property.GetValue(context);
                            if (value != null)
                            {
                                _logger.LogInformation("Found input property: {PropertyName} with value type: {ValueType}", 
                                    property.Name, value.GetType().Name);
                                return value;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogDebug(ex, "Could not access property: {PropertyName}", property.Name);
                        }
                    }
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Could not extract input using reflection");
                return null;
            }
        }

        private async Task SendToPoisonQueue(ErrorMessage errorMessage)
        {
            try
            {
                var queueClient = _queueServiceClient.GetQueueClient("teste-poison");
                
                // Garantir que a fila existe
                await queueClient.CreateIfNotExistsAsync();
                
                var messageJson = JsonSerializer.Serialize(errorMessage);
                await queueClient.SendMessageAsync(messageJson);
                
                _logger.LogInformation("Error message sent to poison queue: {CorrelationId}", errorMessage.CorrelationId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send error message to poison queue: {CorrelationId}", errorMessage.CorrelationId);
            }
        }

        private static OutputBindingData<HttpResponseData>? GetHttpOutputBindingFromMultipleOutputBinding(FunctionContext context)
        {
            // The output binding entry name will be "$return" only when the function return type is HttpResponseData
            var httpOutputBinding = context.GetOutputBindings<HttpResponseData>()
                .FirstOrDefault(b => b.BindingType == "http" && b.Name != "$return");

            return httpOutputBinding;
        }
    }

}

