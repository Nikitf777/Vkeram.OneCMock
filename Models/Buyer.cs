using System.ComponentModel.DataAnnotations;

namespace Vkeram.OneCMock.Models;

public class Buyer
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}
