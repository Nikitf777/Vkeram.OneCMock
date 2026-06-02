using System.ComponentModel.DataAnnotations;

namespace Vkeram.OneCMock.Models;

public class Bill
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string BuyerId { get; set; } = string.Empty;
    public string Buyer { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = "Не оплачен";
    public string ShipmentStatus { get; set; } = "Не отгружен";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<BillItem> Items { get; set; } = new();
}
