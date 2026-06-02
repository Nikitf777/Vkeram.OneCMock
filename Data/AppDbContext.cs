using Microsoft.EntityFrameworkCore;
using Vkeram.OneCMock.Models;

namespace Vkeram.OneCMock.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Buyer> Buyers => Set<Buyer>();
    public DbSet<Bill> Bills => Set<Bill>();
    public DbSet<BillItem> BillItems => Set<BillItem>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
