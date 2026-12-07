using CachedRepositorySample.Data.Contracts;
using CachedRepositorySample.Models;
using Microsoft.EntityFrameworkCore;

namespace CachedRepositorySample.Data;

public sealed class CustomerRepository(AppDbContext context) : IReadOnlyRepository<Customer>
{
    public Customer? GetById(int id) =>
        context.Customers.AsNoTracking().SingleOrDefault(customer => customer.Id == id);

    public IReadOnlyList<Customer> List() =>
        context.Customers.AsNoTracking()
            .OrderBy(customer => customer.Id)
            .Take(1000)
            .ToList()
            .AsReadOnly();
}
