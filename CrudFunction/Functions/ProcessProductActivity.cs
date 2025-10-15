using CrudFunction.Services;
using Microsoft.Azure.Functions.Worker;
using Microsoft.DurableTask;
using Microsoft.Extensions.Logging;

namespace CrudFunction.Functions
{
    public class ProcessProductActivity(ILogger<ProcessProductActivity> logger, ProdutoService produtoService/*, ErrorContextService errorContextService*/)
    {
        [Function(nameof(ProcessProductActivity))]
        public async Task<ProdutoProcessadoResult> Run([ActivityTrigger] ProdutoInfo produto, FunctionContext context)
        {
            logger.LogInformation($"Iniciando processamento do produto {produto.Indice}: {produto.Nome}");
            
            // Armazenar o input no contexto de erro para captura pelo middleware
            //errorContextService.SetInputData(context.InvocationId, produto);

            try
            {
                // Simular um pequeno delay para demonstrar o processamento
                await Task.Delay(1000);

                // SIMULAÇÃO DE ERRO: Se for o produto 5, forçar uma exceção
                if (produto.Indice == 5)
                {
                    logger.LogError($"SIMULANDO ERRO no produto {produto.Indice}!");
                    throw new InvalidOperationException($"Erro simulado no produto {produto.Indice} - Banco de dados indisponível!");
                }

                // Persistir o produto no banco de dados
                var produtoId = await produtoService.CriarProduto(produto.Nome, produto.Valor);

                logger.LogInformation($"Produto {produto.Indice} persistido com sucesso: {produtoId}");

                var result = new ProdutoProcessadoResult
                {
                    ProdutoId = produtoId,
                    Nome = produto.Nome,
                    Indice = produto.Indice,
                    Sucesso = true
                };
                
                // Limpar o contexto de erro após sucesso
                //errorContextService.RemoveInputData(context.InvocationId);
                
                return result;
            }
            catch (Exception ex)
            {
                logger.LogError($"Erro ao processar produto {produto.Indice}: {ex.Message}");
                
                // Re-lançar a exceção para que o middleware possa capturá-la
                // O middleware irá capturar esta exceção e enviar para a fila poison
                throw;
            }
        }
    }
}
