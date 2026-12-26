using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceHub.Api.Contracts;
using ServiceHub.Domain.Customers;
using ServiceHub.Infrastructure.Persistence;

namespace ServiceHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ServiceHubDbContext _dbContext;

    public CustomersController(ServiceHubDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = new Customer(request.FullName, request.PhoneNumber);

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var response = new CustomerResponse(
            customer.Id, customer.FullName, customer.PhoneNumber);

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, response);
    }

        [HttpGet]
    public async Task<ActionResult<List<CustomerResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var customers = await _dbContext.Customers
            .OrderBy(c => c.FullName)
            .Select(c => new CustomerResponse(c.Id, c.FullName, c.PhoneNumber))
            .ToListAsync(cancellationToken);

        return Ok(customers);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> Update(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await _dbContext.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (customer is null)
        {
            return NotFound();
        }

        customer.ChangeFullName(request.FullName);
        customer.ChangePhoneNumber(request.PhoneNumber);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new CustomerResponse(
            customer.Id, customer.FullName, customer.PhoneNumber));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var customer = await _dbContext.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (customer is null)
        {
            return NotFound();
        }

        return Ok(new CustomerResponse(
            customer.Id, customer.FullName, customer.PhoneNumber));
    }
}