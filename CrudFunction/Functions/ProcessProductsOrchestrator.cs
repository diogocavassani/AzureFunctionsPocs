using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CrudFunction.Functions
{
    public class ProcessProductsOrchestrator(ILogger<ProcessProductsOrchestrator> logger)
    {
        [Function(nameof(ProcessProductsOrchestrator))]
        public async Task<List<ProdutoProcessadoResult>> RunOrchestrator(
            [OrchestrationTrigger] TaskOrchestrationContext context)
        {
            logger.LogInformation("Iniciando orquestração de processamento de produtos");

            // Array fixo de 10 produtos para teste
            var produtos = new[]
            {
                new ProdutoInfo { Nome = "Produto 1", Valor = 10.00m, Indice = 1 },
                new ProdutoInfo { Nome = "Produto 2", Valor = 20.00m, Indice = 2 },
                new ProdutoInfo { Nome = "Produto 3", Valor = 30.00m, Indice = 3 },
                new ProdutoInfo { Nome = "Produto 4", Valor = 40.00m, Indice = 4 },
                new ProdutoInfo { Nome = "Produto 5", Valor = 50.00m, Indice = 5 }, // Este será o item que causará erro
                new ProdutoInfo { Nome = "Produto 6", Valor = 60.00m, Indice = 6 },
                new ProdutoInfo { Nome = "Produto 7", Valor = 70.00m, Indice = 7 },
                new ProdutoInfo { Nome = "Produto 8", Valor = 80.00m, Indice = 8 },
                new ProdutoInfo { Nome = "Produto 9", Valor = 90.00m, Indice = 9 },
                new ProdutoInfo { Nome = "Produto 10", Valor = 100.00m, Indice = 10 }
            };

            var resultados = new List<ProdutoProcessadoResult>();

            logger.LogInformation($"Processando {produtos.Length} produtos");

            // Processar cada produto sequencialmente
            for (int i = 0; i < produtos.Length; i++)
            {
                var produto = produtos[i];
                
                logger.LogInformation($"Processando produto {produto.Indice}: {produto.Nome}");

                try
                {
                    // Chamar a activity para persistir o produto
                    var resultado = await context.CallActivityAsync<ProdutoProcessadoResult>(
                        nameof(ProcessProductActivity),
                        produto);

                    resultados.Add(resultado);
                    logger.LogInformation($"Produto {produto.Indice} processado com sucesso: {resultado.ProdutoId}");
                }
                catch (Exception ex)
                {
                    logger.LogError($"Erro ao processar produto {produto.Indice}: {ex.Message}");
                    
                    // Adicionar resultado de erro
                    resultados.Add(new ProdutoProcessadoResult
                    {
                        ProdutoId = Guid.Empty,
                        Nome = produto.Nome,
                        Indice = produto.Indice,
                        Sucesso = false,
                        Erro = ex.Message
                    });

                    // Re-lançar a exceção para forçar o retry da orquestração
                    throw;
                }
            }

            logger.LogInformation($"Orquestração concluída. {resultados.Count(r => r.Sucesso)} produtos processados com sucesso");
            return resultados;
        }
    }

    public class ProdutoInfo
    {
        public string Nome { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public int Indice { get; set; }
    }

    public class ProdutoProcessadoResult
    {
        public Guid ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Indice { get; set; }
        public bool Sucesso { get; set; }
        public string? Erro { get; set; }
    }
}
