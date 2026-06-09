using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vkeram.OneCMock.Data;
using Vkeram.OneCMock.Models;

namespace Vkeram.OneCMock.Controllers;

[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("/demo/hs/products/all")]
    public async Task<IActionResult> GetAll()
    {
        var products = await _db.Products
            .Select(p => new { Id = p.Id.ToString(), p.Name, p.Vat })
            .ToListAsync();
        return Ok(products);
    }

    [HttpGet("/demo/hs/products/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _db.Products
            .Where(p => p.Id == id)
            .Select(p => new { Id = p.Id.ToString(), p.Name, p.Vat })
            .FirstOrDefaultAsync();
        if (product == null)
            return NotFound();
        return Ok(product);
    }

    [HttpPost("/demo/hs/products")]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Vat = request.Vat ?? "20%"
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return Ok(new { Id = product.Id.ToString(), product.Name, product.Vat });
    }

    [HttpPut("/demo/hs/products/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound();
        if (request.Name != null)
            product.Name = request.Name;
        if (request.Vat != null)
            product.Vat = request.Vat;
        await _db.SaveChangesAsync();
        return Ok(new { Id = product.Id.ToString(), product.Name, product.Vat });
    }

    [HttpDelete("/demo/hs/products/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null)
            return NotFound();
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return Ok();
    }
}

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Vat { get; set; }
}

public class UpdateProductRequest
{
    public string? Name { get; set; }
    public string? Vat { get; set; }
}
