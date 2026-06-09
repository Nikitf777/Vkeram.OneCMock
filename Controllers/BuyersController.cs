using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vkeram.OneCMock.Data;
using Vkeram.OneCMock.Models;

namespace Vkeram.OneCMock.Controllers;

[ApiController]
public class BuyersController : ControllerBase
{
    private readonly AppDbContext _db;

    public BuyersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/demo/hs/buyers/all")]
    public async Task<IActionResult> GetAll()
    {
        var buyers = await _db.Buyers
            .Select(b => new { Id = b.Id.ToString(), b.Name })
            .ToListAsync();
        return Ok(buyers);
    }

    [HttpGet("/demo/hs/buyers/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var buyer = await _db.Buyers.FindAsync(id);
        if (buyer == null)
            return NotFound();
        return Ok(new
        {
            Id = buyer.Id.ToString(),
            buyer.Name,
            buyer.Phone,
            buyer.Email,
            buyer.Address
        });
    }

    [HttpPost("/demo/hs/buyers")]
    public async Task<IActionResult> Create([FromBody] CreateBuyerRequest request)
    {
        var buyer = new Buyer
        {
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address
        };
        _db.Buyers.Add(buyer);
        await _db.SaveChangesAsync();
        return Ok(new
        {
            Id = buyer.Id.ToString(),
            buyer.Name,
            buyer.Phone,
            buyer.Email,
            buyer.Address
        });
    }

    [HttpPut("/demo/hs/buyers/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBuyerRequest request)
    {
        var buyer = await _db.Buyers.FindAsync(id);
        if (buyer == null)
            return NotFound();
        if (request.Name != null)
            buyer.Name = request.Name;
        if (request.Phone != null)
            buyer.Phone = request.Phone;
        if (request.Email != null)
            buyer.Email = request.Email;
        if (request.Address != null)
            buyer.Address = request.Address;
        await _db.SaveChangesAsync();
        return Ok(new
        {
            Id = buyer.Id.ToString(),
            buyer.Name,
            buyer.Phone,
            buyer.Email,
            buyer.Address
        });
    }

    [HttpDelete("/demo/hs/buyers/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var buyer = await _db.Buyers.FindAsync(id);
        if (buyer == null)
            return NotFound();
        _db.Buyers.Remove(buyer);
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public class CreateBuyerRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}

public class UpdateBuyerRequest
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}
