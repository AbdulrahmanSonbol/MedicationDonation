using Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Repository
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<string?> GetAsync(string Cachekey)
        {
            var cacheValue = await _database.StringGetAsync(Cachekey);

            return cacheValue.IsNullOrEmpty ? null : cacheValue.ToString();
        }

        public async Task SetAsync(string Cachekey, string value, TimeSpan TimeToLive)
        {
            await _database.StringSetAsync(Cachekey, value, TimeToLive);
        }
    }
}
