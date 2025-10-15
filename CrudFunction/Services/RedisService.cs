using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace CrudFunction.Services
{
    public class RedisService
    {
        private readonly IDistributedCache _cache;

        public RedisService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task SalvarItemFalha(string chave, object valor)
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(7)
            };

            var json = JsonSerializer.Serialize(valor);
            await _cache.SetStringAsync(chave, json, options);
        }

        public async Task<T?> ObterItemFalha<T>(string chave)
        {
            var json = await _cache.GetStringAsync(chave);
            if (string.IsNullOrEmpty(json))
                return default;

            return JsonSerializer.Deserialize<T>(json);
        }
    }
} 