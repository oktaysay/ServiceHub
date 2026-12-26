using System.Net.Http.Json;

namespace ServiceHub.Infrastructure.Erp;

public class ErpClient
{
    private readonly HttpClient _httpClient;

    public ErpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> SendServiceOrderAsync(
        Guid transferId,
        Guid serviceTicketId,
        string description,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/service-orders")
        {
            Content = JsonContent.Create(new { serviceTicketId, description })
        };
        request.Headers.Add("Idempotency-Key", transferId.ToString());

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content
            .ReadFromJsonAsync<ErpServiceOrderResponse>(cancellationToken);

        return body?.DocumentNumber
            ?? throw new HttpRequestException("ERP returned an empty response.");
    }

    private record ErpServiceOrderResponse(string DocumentNumber);
}
