using CachedRepositorySample.Data.Contracts;
using CachedRepositorySample.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CachedRepositorySample.Data;

public sealed class CachedCustomerRepository(
    CustomerRepository repository,
    IMemoryCache cache,
    ILogger<CachedCustomerRepository> logger) : IReadOnlyRepository<Customer>
{
    private const string ListCacheKey = "customers:list";
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromSeconds(20);

    public Customer? GetById(int id)
    {
        var key = $"customers:id:{id}";
        if (cache.TryGetValue<Customer>(key, out var cachedCustomer))
        {
            logger.LogInformation("Cache hit for {CacheKey}", key);
            return cachedCustomer;
        }

        logger.LogInformation("Cache miss for {CacheKey}. Reading from SQLite.", key);
        var customer = repository.GetById(id);
        if (customer is not null)
        {
            cache.Set(key, customer, CacheLifetime);
        }

        return customer;
    }

    public IReadOnlyList<Customer> List()
    {
        if (cache.TryGetValue<IReadOnlyList<Customer>>(ListCacheKey, out var cachedCustomers)
            && cachedCustomers is not null)
        {
            logger.LogInformation("Cache hit for {CacheKey}", ListCacheKey);
            return cachedCustomers;
        }

        logger.LogInformation("Cache miss for {CacheKey}. Reading from SQLite.", ListCacheKey);
        var customers = repository.List();
        return cache.Set(ListCacheKey, customers, CacheLifetime);
    }
}
