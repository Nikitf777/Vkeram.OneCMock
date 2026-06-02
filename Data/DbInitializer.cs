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
            new() { Id = "a1b2c3d4-e5f6-7890-abcd-ef1234567890", Name = "Кирпич красный", Vat = "20%" },
            new() { Id = "b2c3d4e5-f6a7-8901-bcde-f12345678901", Name = "Цемент М400", Vat = "20%" },
            new() { Id = "c3d4e5f6-a7b8-9012-cdef-123456789012", Name = "Песок строительный", Vat = "20%" },
            new() { Id = "d4e5f6a7-b8c9-0123-defa-234567890123", Name = "Щебень 20-40", Vat = "20%" },
            new() { Id = "e5f6a7b8-c9d0-1234-efab-345678901234", Name = "Доска обрезная", Vat = "10%" },
            new() { Id = "f6a7b8c9-d0e1-2345-fabc-456789012345", Name = "Арматура 12мм", Vat = "20%" },
        };

        db.Products.AddRange(products);

        var buyers = new List<Models.Buyer>
        {
            new() { Id = "11111111-1111-1111-1111-111111111111", Name = "ООО СтройГарант", Phone = "+7(495)111-22-33", Email = "info@stroygarant.ru", Address = "г. Москва, ул. Строителей, д. 15" },
            new() { Id = "22222222-2222-2222-2222-222222222222", Name = "ИП Иванов А.А.", Phone = "+7(812)444-55-66", Email = "ivanov@mail.ru", Address = "г. Санкт-Петербург, Невский пр., д. 100" },
            new() { Id = "33333333-3333-3333-3333-333333333333", Name = "ЗАО СпецСтройМонтаж", Phone = "+7(843)777-88-99", Email = "sales@ssm.ru", Address = "г. Казань, ул. Баумана, д. 10" },
        };

        db.Buyers.AddRange(buyers);

        await db.SaveChangesAsync();
    }
}
