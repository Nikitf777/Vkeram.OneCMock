using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vkeram.OneCMock.Data;
using Vkeram.OneCMock.Models;

namespace Vkeram.OneCMock.Controllers;

[ApiController]
public class BillsController : ControllerBase
{
    private readonly AppDbContext _db;

    public BillsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("/demo/hs/bills/create")]
    public async Task<IActionResult> Create([FromBody] CreateBillRequest request)
    {
        var buyer = await _db.Buyers.FindAsync(request.BuyerId);
        if (buyer == null)
            return BadRequest(new { error = "Buyer not found" });

        var bill = new Bill
        {
            BuyerId = request.BuyerId,
            Buyer = buyer.Name,
            Items = request.Products.Select(p => new BillItem
            {
                ProductId = p.Id,
                Quantity = p.Quantity,
                Price = p.Price,
                DiscountPercent = p.DiscountPercent
            }).ToList()
        };
        _db.Bills.Add(bill);
        await _db.SaveChangesAsync();
        return Ok(new { bill.Id });
    }

    [HttpGet("/demo/hs/bills/{billId}")]
    public async Task<IActionResult> GetStatus(string billId)
    {
        var bill = await _db.Bills.FindAsync(billId);
        if (bill == null)
            return NotFound();
        return Ok(new
        {
            bill.Id,
            bill.BuyerId,
            bill.Buyer,
            bill.PaymentStatus,
            bill.ShipmentStatus
        });
    }

    [HttpPut("/demo/hs/bills/status")]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateBillStatusRequest request)
    {
        var bill = await _db.Bills.FindAsync(request.BillId);
        if (bill == null)
            return NotFound();
        bill.PaymentStatus = request.PaymentStatus;
        bill.ShipmentStatus = request.ShipmentStatus;
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("/demo/hs/bills")]
    public async Task<IActionResult> GetAll()
    {
        var bills = await _db.Bills
            .Include(b => b.Items)
            .Select(b => new
            {
                b.Id,
                b.BuyerId,
                b.Buyer,
                b.PaymentStatus,
                b.ShipmentStatus,
                b.CreatedAt,
                Items = b.Items.Select(i => new
                {
                    i.Id,
                    i.ProductId,
                    i.Quantity,
                    i.Price,
                    i.DiscountPercent
                })
            })
            .ToListAsync();
        return Ok(bills);
    }

    [HttpPut("/demo/hs/bills/{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateBillRequest request)
    {
        var bill = await _db.Bills.Include(b => b.Items).FirstOrDefaultAsync(b => b.Id == id);
        if (bill == null)
            return NotFound();
        if (request.BuyerId != null)
        {
            var buyer = await _db.Buyers.FindAsync(request.BuyerId);
            if (buyer == null)
                return BadRequest(new { error = "Buyer not found" });
            bill.BuyerId = request.BuyerId;
            bill.Buyer = buyer.Name;
        }
        if (request.PaymentStatus != null)
            bill.PaymentStatus = request.PaymentStatus;
        if (request.ShipmentStatus != null)
            bill.ShipmentStatus = request.ShipmentStatus;
        if (request.Products != null)
        {
            _db.BillItems.RemoveRange(bill.Items);
            bill.Items = request.Products.Select(p => new BillItem
            {
                ProductId = p.Id,
                Quantity = p.Quantity,
                Price = p.Price,
                DiscountPercent = p.DiscountPercent,
                BillId = bill.Id
            }).ToList();
        }
        await _db.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("/demo/hs/bills/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var bill = await _db.Bills.Include(b => b.Items).FirstOrDefaultAsync(b => b.Id == id);
        if (bill == null)
            return NotFound();
        _db.BillItems.RemoveRange(bill.Items);
        _db.Bills.Remove(bill);
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public class CreateBillRequest
{
    public string BuyerId { get; set; } = string.Empty;
    public List<BillProductItem> Products { get; set; } = new();
}

public class BillProductItem
{
    public string Id { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public int DiscountPercent { get; set; }
}

public class UpdateBillStatusRequest
{
    public string BillId { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string ShipmentStatus { get; set; } = string.Empty;
}

public class UpdateBillRequest
{
    public string? BuyerId { get; set; }
    public string? PaymentStatus { get; set; }
    public string? ShipmentStatus { get; set; }
    public List<BillProductItem>? Products { get; set; }
}
