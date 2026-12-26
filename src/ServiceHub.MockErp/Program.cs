using System.Collections.Concurrent;
using System.Text;
using System.Xml.Linq;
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

XNamespace soap = "http://schemas.xmlsoap.org/soap/envelope/";
XNamespace erp = "urn:servicehub:mock-erp";

var materials = new Dictionary<string, int>
{
    ["SCR-S24"] = 40,
    ["BAT-S24"] = 15
};

app.MapPost("/soap/materials", async (HttpRequest request, CancellationToken cancellationToken) =>
{
    var document = await XDocument.LoadAsync(
        request.Body, LoadOptions.None, cancellationToken);
    var code = document.Descendants(erp + "MaterialCode").FirstOrDefault()?.Value ?? "";

    if (!materials.TryGetValue(code, out var quantity))
    {
        return SoapResult(
            new XElement(soap + "Fault",
                new XElement("faultcode", "soap:Client"),
                new XElement("faultstring", "Material was not found.")),
            StatusCodes.Status500InternalServerError);
    }

    return SoapResult(
        new XElement(erp + "GetMaterialStockResponse",
            new XElement(erp + "MaterialCode", code),
            new XElement(erp + "Quantity", quantity)),
        StatusCodes.Status200OK);
});

app.Run();

IResult SoapResult(XElement content, int statusCode)
{
    var envelope = new XElement(soap + "Envelope",
        new XAttribute(XNamespace.Xmlns + "soap", soap),
        new XElement(soap + "Body", content));

    return Results.Text(envelope.ToString(), "text/xml", Encoding.UTF8, statusCode);
}

record ServiceOrderRequest(Guid ServiceTicketId, string Description);

record ServiceOrderResponse(string DocumentNumber, bool AlreadyProcessed);
