using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

namespace Vkeram.OneCMock.Tests;

public class ProductsControllerTests : BaseIntegrationTest
{
    public ProductsControllerTests(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task GetAll_ReturnsProductsList()
    {
        var response = await _client.GetAsync("/demo/hs/products/all");
        response.EnsureSuccessStatusCode();
        var products = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();
        Assert.NotNull(products);
        Assert.NotEmpty(products);
    }

    [Fact]
    public async Task GetById_ExistingProduct_ReturnsProduct()
    {
        var allResponse = await _client.GetAsync("/demo/hs/products/all");
        var all = await allResponse.Content.ReadFromJsonAsync<List<ProductResponse>>();
        var id = all!.First().Id;

        var response = await _client.GetAsync($"/demo/hs/products/{id}");
        response.EnsureSuccessStatusCode();
        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(product);
        Assert.Equal(id, product.Id);
    }

    [Fact]
    public async Task GetById_NonExistingProduct_Returns404()
    {
        var response = await _client.GetAsync("/demo/hs/products/nonexistent-id");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsCreatedProduct()
    {
        var request = new { Name = "Тестовый товар", Vat = "18%" };
        var response = await _client.PostAsJsonAsync("/demo/hs/products", request);
        response.EnsureSuccessStatusCode();
        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(product);
        Assert.Equal("Тестовый товар", product.Name);
        Assert.Equal("18%", product.Vat);
    }

    [Fact]
    public async Task Create_WithCustomId_ReturnsProductWithId()
    {
        var customId = "custom-id-123";
        var request = new { Id = customId, Name = "Товар с ID", Vat = "10%" };
        var response = await _client.PostAsJsonAsync("/demo/hs/products", request);
        response.EnsureSuccessStatusCode();
        var product = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal(customId, product!.Id);
    }

    [Fact]
    public async Task Update_ExistingProduct_ChangesNameAndVat()
    {
        var allResponse = await _client.GetAsync("/demo/hs/products/all");
        var all = await allResponse.Content.ReadFromJsonAsync<List<ProductResponse>>();
        var id = all!.First().Id;

        var updateRequest = new { Name = "Обновлённый товар", Vat = "10%" };
        var response = await _client.PutAsJsonAsync($"/demo/hs/products/{id}", updateRequest);
        response.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/products/{id}");
        var product = await getResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal("Обновлённый товар", product!.Name);
        Assert.Equal("10%", product.Vat);
    }

    [Fact]
    public async Task Update_NonExistingProduct_Returns404()
    {
        var response = await _client.PutAsJsonAsync("/demo/hs/products/nonexistent",
            new { Name = "test" });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingProduct_RemovesProduct()
    {
        var createResponse = await _client.PostAsJsonAsync("/demo/hs/products",
            new { Name = "На удаление", Vat = "20%" });
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();

        var deleteResponse = await _client.DeleteAsync($"/demo/hs/products/{created!.Id}");
        deleteResponse.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistingProduct_Returns404()
    {
        var response = await _client.DeleteAsync("/demo/hs/products/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Unauthorized_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/demo/hs/products/all");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task WrongCredentials_Returns401()
    {
        var client = _factory.CreateClient();
        var credentials = Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes("wrong:wrong"));
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", credentials);
        var response = await client.GetAsync("/demo/hs/products/all");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

public class ProductResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Vat { get; set; }
}
