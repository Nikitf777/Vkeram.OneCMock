using Microsoft.EntityFrameworkCore;
using Vkeram.OneCMock.Data;

namespace Vkeram.OneCMock.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (await db.Products.AnyAsync())
            return;

        var products = new List<Models.Product>
        {
            new() { Name = "Кирпич керамический рядовой полнотелый одинарный Цех 1", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый профильный", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый профильный №2", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый одинарный Линия 2", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый профильный Угловой", Vat = "20%" },
            new() { Name = "Камень керамический рядовой", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый профильный Карниз", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой пустотелый утолщенный", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый профильный Евро", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый профильный Гладкий", Vat = "20%" },
            new() { Name = "Кирпич керамический рядовой полнотелый \"miniBrick\n", Vat = "20%" },
        };

        db.Products.AddRange(products);

        var buyers = new List<Models.Buyer>
        {
            new() { Name = "ООО СтройГарант", Phone = "+7(495)111-22-33", Email = "info@stroygarant.ru", Address = "г. Москва, ул. Строителей, д. 15" },
            new() { Name = "ИП Иванов А.А.", Phone = "+7(812)444-55-66", Email = "ivanov@mail.ru", Address = "г. Санкт-Петербург, Невский пр., д. 100" },
            new() { Name = "ЗАО СпецСтройМонтаж", Phone = "+7(843)777-88-99", Email = "sales@ssm.ru", Address = "г. Казань, ул. Баумана, д. 10" },
        };

        db.Buyers.AddRange(buyers);

        await db.SaveChangesAsync();
    }
}
