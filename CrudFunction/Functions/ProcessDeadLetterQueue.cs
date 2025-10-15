using CrudFunction.Services;
using Microsoft.Azure.Functions.Worker;
using System.Text.Json;

namespace CrudFunction
{
    public class ProcessDeadLetterQueue(RedisService redisService)
    {
        [Function(nameof(ProcessDeadLetterQueue))]
        public async Task Run([QueueTrigger("create-product-poison", Connection = "StorageConnection")] string message)
        {
            try
            {
                var produto = JsonSerializer.Deserialize<ProdutoQueue>(message);
                if (produto != null)
                {
                    var chave = $"falha_produto_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid()}";
                    await redisService.SalvarItemFalha(chave, produto);
                }
            }
            catch (Exception)
            {
                // Log do erro
                throw;
            }
        }
    }
} 