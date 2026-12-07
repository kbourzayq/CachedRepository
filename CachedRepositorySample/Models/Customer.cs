namespace CachedRepositorySample.Models;

public sealed class Customer : BaseEntity
{
    public required string Name { get; init; }
    public required string LastName { get; init; }
    public required string Address { get; init; }
}
