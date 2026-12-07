using System.Diagnostics;
using CachedRepositorySample.Data.Contracts;
using CachedRepositorySample.DTO;
using CachedRepositorySample.Models;
using Microsoft.AspNetCore.Mvc;

namespace CachedRepositorySample.Controllers;

[ApiController]
[Route("api/customer")]
public sealed class CustomerController(IReadOnlyRepository<Customer> repository) : ControllerBase
{
    [HttpGet]
    public ActionResult<CustomerListDto> GetAll()
    {
        var startTimestamp = Stopwatch.GetTimestamp();
        var customers = repository.List();
        var elapsedMilliseconds = (long)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;

        return Ok(new CustomerListDto(customers, elapsedMilliseconds));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Customer>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Customer> GetById(int id)
    {
        var customer = repository.GetById(id);
        return customer is null ? NotFound() : Ok(customer);
    }
}
