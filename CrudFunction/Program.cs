using CrudFunction.Extensions;
using CrudFunction.Middlewares;
using CrudFunction.Services;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Azure.Storage.Queues;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication(builder =>
    {
        builder.UseMiddleware<ExceptionHandlingMiddleware>();
    })
    .ConfigureServices((context, services) =>
    {
        services.AddServices(context.Configuration);
        
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = context.Configuration.GetConnectionString("RedisConnection");
            options.InstanceName = "CrudFunction:";
        });

        // Registrar QueueServiceClient para o middleware de exception handling
        services.AddSingleton<QueueServiceClient>(provider =>
        {
            var connectionString = context.Configuration["StorageConnection"];
            return new QueueServiceClient(connectionString);
        });
    })
    .Build();

host.AplicarMigracao();

host.Run();
