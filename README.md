# CachedRepository

CachedRepository is a small ASP.NET Core API that shows how to add caching to a repository. It reads customers from SQLite through EF Core and uses .NET's in-memory cache to avoid repeating the same database query.

## The idea behind the pattern

A controller asks a repository for data. If each request runs the same query, the database does the same work over and over. A cached repository wraps the database repository and decides when to reuse an earlier result.

```text
CustomerController → IReadOnlyRepository<Customer>
                       └─ CachedCustomerRepository
                            ├─ hit  → return data from memory
                            └─ miss → CustomerRepository → EF Core → SQLite
```

[CustomerRepository](CachedRepositorySample/Data/CustomerRepository.cs) owns the queries. [CachedCustomerRepository](CachedRepositorySample/Data/CachedCustomerRepository.cs) implements the same interface and owns the cache keys and expiration. Dependency injection gives the controller the cached repository, so the controller just asks for the list or for a customer by ID.

The list uses one cache entry, and each customer lookup uses a separate entry keyed by ID. An entry expires 20 seconds after it is stored. The cache is local to the running process, so restarting the app clears it. An unknown customer returns HTTP 404, and the repository skips caching that result.

## Run the sample

Install the .NET 10 SDK and run these commands from the repository root.

```bash
dotnet build CachedRepositorySample.slnx
dotnet run --project CachedRepositorySample
```

The example runs at `http://localhost:5079`. On startup, it creates `CachedRepositorySample/customers.db` and seeds ten customers with IDs 1–10. On later starts it reuses the database. To reset the sample data, stop the app, delete `CachedRepositorySample/customers.db` and any accompanying `customers.db-*` files, then start the app again.

## See the cache in action

Run both pairs of requests in a second terminal. The list returns customers and the time spent in the repository. The individual endpoint returns one customer.

```bash
curl -fsS http://localhost:5079/api/customer
curl -fsS http://localhost:5079/api/customer
curl -fsS http://localhost:5079/api/customer/1
curl -fsS http://localhost:5079/api/customer/1
```

On a fresh run, the app logs a `Cache miss` followed by a `Cache hit` for `customers:list`, then the same sequence for `customers:id:1`. Wait at least 20 seconds and repeat the requests to see new misses. SQLite queries can take less than a millisecond, so the cache logs are a better way to tell which path a request used.

Try `GET /api/customer/2` to see a separate cache entry and `GET /api/customer/999` to see a 404. The development server also serves the [OpenAPI document](http://localhost:5079/openapi/v1.json).
