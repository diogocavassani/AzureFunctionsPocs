using Azure.Storage.Queues.Models;
using CrudFunction.Services;
using Microsoft.Azure.Functions.Worker;
using System.Text.Json;

namespace CrudFunction
{
    public record ProdutoQueue(string Nome, decimal Valor);
    public class CrudProdutoFunction(ProdutoService produtoService)
    {

        [Function(nameof(CrudProdutoFunction))]
        public async Task Run([QueueTrigger("create-product", Connection = "StorageConnection")] ProdutoQueue produto)
        {
            await produtoService.CriarProduto(produto.Nome, produto.Valor);

        }
    }
}
