using System.Net;
using System.Text;
using System.Xml.Linq;

namespace ServiceHub.Infrastructure.Erp;

public class ErpSoapClient
{
    private static readonly XNamespace Soap = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace Erp = "urn:servicehub:mock-erp";

    private readonly HttpClient _httpClient;

    public ErpSoapClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<int?> GetMaterialStockAsync(
        string materialCode, CancellationToken cancellationToken)
    {
        var envelope = new XElement(Soap + "Envelope",
            new XAttribute(XNamespace.Xmlns + "soap", Soap),
            new XElement(Soap + "Body",
                new XElement(Erp + "GetMaterialStock",
                    new XElement(Erp + "MaterialCode", materialCode))));

        using var request = new HttpRequestMessage(HttpMethod.Post, "/soap/materials")
        {
            Content = new StringContent(envelope.ToString(), Encoding.UTF8, "text/xml")
        };
        request.Headers.Add("SOAPAction", "\"urn:servicehub:mock-erp/GetMaterialStock\"");

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.InternalServerError)
        {
            response.EnsureSuccessStatusCode();
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var document = await XDocument.LoadAsync(stream, LoadOptions.None, cancellationToken);
        var fault = document.Descendants(Soap + "Fault").FirstOrDefault();

        if (fault is not null)
        {
            var faultCode = fault.Element("faultcode")?.Value ?? "";

            return faultCode.EndsWith("Client")
                ? null
                : throw new HttpRequestException("ERP returned a SOAP fault.");
        }

        return (int)document.Descendants(Erp + "Quantity").Single();
    }
}
