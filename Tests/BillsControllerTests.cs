using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Vkeram.OneCMock.Tests;

public class BillsControllerTests : BaseIntegrationTest
{
    public BillsControllerTests(CustomWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task CreateBill_WithExistingBuyer_ReturnsBillId()
    {
        var allBuyers = await _client.GetAsync("/demo/hs/buyers/all");
        var buyers = await allBuyers.Content.ReadFromJsonAsync<List<BuyerListResponse>>();
        var buyerId = buyers!.First().Id;

        var request = new
        {
            BuyerId = buyerId,
            Products = new[]
            {
                new { Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890", Quantity = 100, Price = 25.5m, DiscountPercent = 5 }
            }
        };

        var response = await _client.PostAsJsonAsync("/demo/hs/bills/create", request);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<CreateBillResponse>();
        Assert.NotNull(result);
        Assert.NotEmpty(result.Id);
    }

    [Fact]
    public async Task CreateBill_NonExistingBuyer_Returns400()
    {
        var request = new
        {
            BuyerId = "nonexistent-buyer",
            Products = new[]
            {
                new { Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890", Quantity = 10, Price = 100m, DiscountPercent = 0 }
            }
        };
        var response = await _client.PostAsJsonAsync("/demo/hs/bills/create", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetBillStatus_ExistingBill_ReturnsStatus()
    {
        var billId = await CreateTestBill();

        var response = await _client.GetAsync($"/demo/hs/bills/{billId}");
        response.EnsureSuccessStatusCode();
        var status = await response.Content.ReadFromJsonAsync<BillStatusResponse>();
        Assert.NotNull(status);
        Assert.Equal(billId, status.Id);
        Assert.Equal("Не оплачен", status.PaymentStatus);
        Assert.Equal("Не отгружен", status.ShipmentStatus);
    }

    [Fact]
    public async Task GetBillStatus_NonExistingBill_Returns404()
    {
        var response = await _client.GetAsync("/demo/hs/bills/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateBillStatus_ChangesPaymentAndShipmentStatus()
    {
        var billId = await CreateTestBill();

        var request = new
        {
            BillId = billId,
            PaymentStatus = "Оплачен",
            ShipmentStatus = "Отгружен"
        };
        var response = await _client.PutAsJsonAsync("/demo/hs/bills/status", request);
        response.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/bills/{billId}");
        var status = await getResponse.Content.ReadFromJsonAsync<BillStatusResponse>();
        Assert.Equal("Оплачен", status!.PaymentStatus);
        Assert.Equal("Отгружен", status.ShipmentStatus);
    }

    [Fact]
    public async Task UpdateBillStatus_NonExistingBill_Returns404()
    {
        var request = new
        {
            BillId = "nonexistent",
            PaymentStatus = "Оплачен",
            ShipmentStatus = "Отгружен"
        };
        var response = await _client.PutAsJsonAsync("/demo/hs/bills/status", request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAllBills_ReturnsList()
    {
        await CreateTestBill();

        var response = await _client.GetAsync("/demo/hs/bills");
        response.EnsureSuccessStatusCode();
        var bills = await response.Content.ReadFromJsonAsync<List<BillDetailResponse>>();
        Assert.NotNull(bills);
        Assert.NotEmpty(bills);
    }

    [Fact]
    public async Task UpdateBill_ChangesBuyer()
    {
        var billId = await CreateTestBill();
        var allBuyers = await _client.GetAsync("/demo/hs/buyers/all");
        var buyers = await allBuyers.Content.ReadFromJsonAsync<List<BuyerListResponse>>();
        var newBuyerId = buyers!.Last().Id;

        var request = new { BuyerId = newBuyerId };
        var response = await _client.PutAsJsonAsync($"/demo/hs/bills/{billId}", request);
        response.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/bills/{billId}");
        var bill = await getResponse.Content.ReadFromJsonAsync<BillDetailResponse>();
        Assert.Equal(newBuyerId, bill!.BuyerId);
    }

    [Fact]
    public async Task Delete_ExistingBill_RemovesBill()
    {
        var billId = await CreateTestBill();

        var response = await _client.DeleteAsync($"/demo/hs/bills/{billId}");
        response.EnsureSuccessStatusCode();

        var getResponse = await _client.GetAsync($"/demo/hs/bills/{billId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistingBill_Returns404()
    {
        var response = await _client.DeleteAsync("/demo/hs/bills/nonexistent");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<string> CreateTestBill()
    {
        var allBuyers = await _client.GetAsync("/demo/hs/buyers/all");
        var buyers = await allBuyers.Content.ReadFromJsonAsync<List<BuyerListResponse>>();
        var buyerId = buyers!.First().Id;

        var request = new
        {
            BuyerId = buyerId,
            Products = new[]
            {
                new { Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890", Quantity = 50, Price = 30m, DiscountPercent = 3 }
            }
        };
        var response = await _client.PostAsJsonAsync("/demo/hs/bills/create", request);
        var result = await response.Content.ReadFromJsonAsync<CreateBillResponse>();
        return result!.Id;
    }
}

public class CreateBillResponse
{
    public string Id { get; set; } = string.Empty;
}

public class BillStatusResponse
{
    public string Id { get; set; } = string.Empty;
    public string Buyer { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string ShipmentStatus { get; set; } = string.Empty;
}

public class BillDetailResponse
{
    public string Id { get; set; } = string.Empty;
    public string BuyerId { get; set; } = string.Empty;
    public string Buyer { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string ShipmentStatus { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<BillItemResponse> Items { get; set; } = new();
}

public class BillItemResponse
{
    public string Id { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public int DiscountPercent { get; set; }
}
