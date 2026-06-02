using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Vkeram.OneCMock.Tests;

public class BuyersControllerTests : BaseIntegrationTest
{
    public BuyersControllerTests(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task GetAll_ReturnsBuyersList()
    {
        var response = await _client.GetAsync("/demo/hs/buyers/all");
        response.EnsureSuccessStatusCode();
        var buyers = await response.Content.ReadFromJsonAsync<List<BuyerListResponse>>();
        Assert.NotNull(buyers);
        Assert.NotEmpty(buyers);
    }

    [Fact]
    public async Task GetById_ExistingBuyer_ReturnsDetail()
    {
        var allResponse = await _client.GetAsync("/demo/hs/buyers/all");
        var all = await allResponse.Content.ReadFromJsonAsync<List<BuyerListResponse>>();
        var id = all!.First().Id;

        var response = await _client.GetAsync($"/demo/hs/buyers/{id}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.TryGetProperty("Id", out _));
        Assert.True(json.TryGetProperty("Name", out _));
    }

    [Fact]
    public async Task GetById_NonExistingBuyer_Returns404()
    {
        var response = await _client.GetAsync("/demo/hs/buyers/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsCreatedBuyer()
    {
        var request = new { Name = "Новый покупатель", Phone = "+7(999)000-11-22", Email = "new@test.ru", Address = "г. Тест" };
        var response = await _client.PostAsJsonAsync("/demo/hs/buyers", request);
        response.EnsureSuccessStatusCode();
        var buyer = await response.Content.ReadFromJsonAsync<BuyerDetailResponse>();
        Assert.NotNull(buyer);
        Assert.Equal("Новый покупатель", buyer.Name);
        Assert.Equal("+7(999)000-11-22", buyer.Phone);
    }

    [Fact]
    public async Task Update_ExistingBuyer_ChangesFields()
    {
        var createResponse = await _client.PostAsJsonAsync("/demo/hs/buyers",
            new { Name = "На обновление", Phone = "+7(111)111-11-11" });
        var created = await createResponse.Content.ReadFromJsonAsync<BuyerDetailResponse>();

        var updateRequest = new { Name = "Обновлённый покупатель", Phone = "+7(222)222-22-22" };
        var response = await _client.PutAsJsonAsync($"/demo/hs/buyers/{created!.Id}", updateRequest);
        response.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/buyers/{created.Id}");
        var buyer = await getResponse.Content.ReadFromJsonAsync<BuyerDetailResponse>();
        Assert.Equal("Обновлённый покупатель", buyer!.Name);
        Assert.Equal("+7(222)222-22-22", buyer.Phone);
    }

    [Fact]
    public async Task Delete_ExistingBuyer_RemovesBuyer()
    {
        var createResponse = await _client.PostAsJsonAsync("/demo/hs/buyers",
            new { Name = "На удаление" });
        var created = await createResponse.Content.ReadFromJsonAsync<BuyerDetailResponse>();

        var response = await _client.DeleteAsync($"/demo/hs/buyers/{created!.Id}");
        response.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/buyers/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistingBuyer_Returns404()
    {
        var response = await _client.DeleteAsync("/demo/hs/buyers/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

public class BuyerListResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public class BuyerDetailResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}
