using CrudFunction.Data.Context;
using CrudFunction.Entidades;

namespace CrudFunction.Data
{
    public class ProdutoRepositorio(ApplicationDbContext dbContext)
    {
        public async Task SalvarProduto(Produto produto)
        {
            await dbContext.Produtos.AddAsync(produto);
            await dbContext.SaveChangesAsync();
        }
    }
}
