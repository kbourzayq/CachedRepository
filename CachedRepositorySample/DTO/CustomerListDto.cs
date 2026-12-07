using CachedRepositorySample.Models;

namespace CachedRepositorySample.DTO;

public sealed record CustomerListDto(IReadOnlyList<Customer> Customers, long ElapsedTimeMilliseconds);
