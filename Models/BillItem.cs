using System.ComponentModel.DataAnnotations;

namespace Vkeram.OneCMock.Models;

public class BillItem
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string BillId { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public int DiscountPercent { get; set; }
}
