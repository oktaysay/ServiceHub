using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ServiceHub.Api.Contracts;

namespace ServiceHub.IntegrationTests;

public class CustomerApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public CustomerApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCustomers_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateCustomer_WithToken_SavesCustomer()
    {
        await SignInAsync();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/customers", new CreateCustomerRequest("Ayse Demir", "5550001122"));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var saved = await _client.GetFromJsonAsync<CustomerResponse>(
            createResponse.Headers.Location);

        Assert.Equal("Ayse Demir", saved!.FullName);
    }

    private async Task SignInAsync()
    {
        const string email = "user@servicehub.test";
        const string password = "Test123!";

        await _client.PostAsJsonAsync(
            "/api/auth/register", new RegisterRequest(email, password));

        var loginResponse = await _client.PostAsJsonAsync(
            "/api/auth/login", new LoginRequest(email, password));
        var tokens = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
    }
}
