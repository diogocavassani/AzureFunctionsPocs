using CrudFunction.Data;
using CrudFunction.Entidades;
using Microsoft.Extensions.Logging;

namespace CrudFunction.Services
{
    public class ProdutoService(ILogger<ProdutoService> logger, ProdutoRepositorio produtoRepositorio)
    {
        public async Task<Guid> CriarProduto(string nome, decimal valor)
        {
            logger.LogInformation("Criando um novo produto");
            var produto = new Produto(nome, valor);
            await produtoRepositorio.SalvarProduto(produto);
            logger.LogInformation($"Produto criado com sucessso: {produto.Id}");
            return produto.Id;
        }
    }
}
