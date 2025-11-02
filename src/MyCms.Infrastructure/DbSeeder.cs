using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyCms.Domain.Entities;

namespace MyCms.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<AppDbContext>();
        var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        // Roles
        foreach (var r in new[] { "Owner", "Admin", "Editor", "Customer" })
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole(r));

        // Admin user
        var adminEmail = "admin@mycms.local";
        var admin = await userMgr.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            await userMgr.CreateAsync(admin, "Admin@12345");
            await userMgr.AddToRolesAsync(admin, new[] { "Owner", "Admin" });
        }

        // Sample data
        if (!await db.Posts.AnyAsync())
        {
            db.Posts.Add(new Post
            {
                Id = Guid.NewGuid(),
                Type = "post",
                Title = "Hello World",
                Slug = "hello-world",
                Content = "This is your first post.",
                Published = true,
                PublishedAt = DateTimeOffset.UtcNow
            });
        }

        if (!await db.Products.AnyAsync())
        {
            db.Products.Add(new Product
            {
                Id = Guid.NewGuid(),
                Sku = "SKU-001",
                Name = "Sample Product",
                Slug = "sample-product",
                Price = 199000,
                Stock = 10,
                Active = true
            });
        }

        await db.SaveChangesAsync();
    }
}
