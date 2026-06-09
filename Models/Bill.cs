using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vkeram.OneCMock.Models;

public class Bill
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int BuyerId { get; set; }
    public string Buyer { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = "Не оплачен";
    public string ShipmentStatus { get; set; } = "Не отгружен";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<BillItem> Items { get; set; } = new();
}
