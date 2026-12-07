using CachedRepositorySample.Models;

namespace CachedRepositorySample.Data;

internal static class DemoData
{
    public static void Seed(AppDbContext context)
    {
        if (context.Customers.Any())
        {
            return;
        }

        var customers = Enumerable.Range(1, 10).Select(id => new Customer
        {
            Id = id,
            Name = $"Customer {id}",
            LastName = $"Last name {id}",
            Address = $"Address {id}"
        });

        context.Customers.AddRange(customers);
        context.SaveChanges();
    }
}
