using CrudFunction.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CrudFunction.Extensions
{
    public static class HostExtensions
    {
        internal static void AplicarMigracao(this IHost host)
        {
            using var scope = host.Services.CreateScope();

            using var applicationDbContext =
                scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            applicationDbContext.Database.Migrate();
        }
    }
}
