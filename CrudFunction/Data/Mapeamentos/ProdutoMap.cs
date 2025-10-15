using CrudFunction.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrudFunction.Data.Mapeamentos
{
    public class ProdutoMap : IEntityTypeConfiguration<Produto>
    {
        public void Configure(EntityTypeBuilder<Produto> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Nome).HasColumnType("varchar(50)").HasMaxLength(50);
            builder.Property(p => p.Valor).HasColumnType("decimal(10,2)");
        }
    }
}
