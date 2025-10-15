using CrudFunction.Data;
using CrudFunction.Data.Context;
using CrudFunction.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CrudFunction.Extensions
{
    public static class BuilderExtensions
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddLogging();
            
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration["SqlServer"], 
                sqlServerOptionsAction: sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
                })
            );

            services.AddScoped<ProdutoService>();
            services.AddScoped<ProdutoRepositorio>();
            services.AddScoped<RedisService>();
            //services.AddSingleton<ErrorContextService>();

            //services.AddScoped<IProductService, ProductService>();
            //services.AddSingleton<AsyncPolicy>(
            //                WaitAndRetryExtensions.CreateWaitAndRetryPolicy(new[]
            //                {
            //                    TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(4), TimeSpan.FromSeconds(7)
            //                }));
        }
    }
}
