using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;

// SIMULATION: this app imitates an ERP system for development. It is not a real ERP.
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var documents = new ConcurrentDictionary<string, string>();
var lastNumber = 0;

app.MapPost("/api/service-orders", (
    ServiceOrderRequest request,
    [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey) =>
{
    if (string.IsNullOrWhiteSpace(idempotencyKey))
    {
        return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            detail: "Idempotency-Key header is required.");
    }

    var newNumber = $"ERP-{Interlocked.Increment(ref lastNumber):D6}";
    var documentNumber = documents.GetOrAdd(idempotencyKey, newNumber);
    var alreadyProcessed = documentNumber != newNumber;

    return Results.Ok(new ServiceOrderResponse(documentNumber, alreadyProcessed));
});

app.Run();

record ServiceOrderRequest(Guid ServiceTicketId, string Description);

record ServiceOrderResponse(string DocumentNumber, bool AlreadyProcessed);
