using System.Net.Http.Headers;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Vkeram.OneCMock.Data;

namespace Vkeram.OneCMock;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = null;
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            DbInitializer.SeedAsync(db).Wait();
        }

        app.UseCors();

        app.Use(async (context, next) =>
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            if (authHeader == null)
            {
                context.Response.StatusCode = 401;
                context.Response.Headers.WWWAuthenticate = "Basic";
                return;
            }

            var authHeaderValue = AuthenticationHeaderValue.Parse(authHeader);
            if (authHeaderValue.Scheme != "Basic")
            {
                context.Response.StatusCode = 401;
                return;
            }

            var configUsername = app.Configuration["Auth:Username"] ?? "admin";
            var configPassword = app.Configuration["Auth:Password"] ?? "admin";

            var credentialBytes = Convert.FromBase64String(authHeaderValue.Parameter ?? "");
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);
            var username = credentials[0];
            var password = credentials.Length > 1 ? credentials[1] : "";

            if (username != configUsername || password != configPassword)
            {
                context.Response.StatusCode = 401;
                return;
            }

            await next();
        });

        app.MapControllers();

        app.Run();
    }
}
