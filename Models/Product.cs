using System.ComponentModel.DataAnnotations;

namespace Vkeram.OneCMock.Models;

public class Product
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Vat { get; set; } = "20%";
}
