using CachedRepositorySample.Data;
using CachedRepositorySample.Data.Contracts;
using CachedRepositorySample.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = Path.Combine(builder.Environment.ContentRootPath, "customers.db")
}.ToString();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(connectionString)
    .UseSeeding((context, _) => DemoData.Seed((AppDbContext)context)));
builder.Services.AddMemoryCache();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<IReadOnlyRepository<Customer>, CachedCustomerRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    database.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();
