using CachedRepositorySample.Models;
using Microsoft.EntityFrameworkCore;

namespace CachedRepositorySample.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
}
