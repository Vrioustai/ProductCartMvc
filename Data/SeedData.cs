using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductCartMvc.Models;

namespace ProductCartMvc.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var context = provider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = ["Admin", "User"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@shopdemo.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Laptop", Description = "Các dòng máy tính xách tay" },
                new() { Name = "Chuột", Description = "Chuột gaming và văn phòng" },
                new() { Name = "Bàn phím", Description = "Bàn phím cơ và văn phòng" },
                new() { Name = "Tai nghe", Description = "Tai nghe có dây và không dây" },
                new() { Name = "Màn hình", Description = "Màn hình học tập và làm việc" }
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.Products.AnyAsync())
        {
            var categories = await context.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);
            var products = new List<Product>
            {
                new Product {
                    Name = "Laptop ASUS VivoBook",
                    ImageUrl = "/images/products/asus.jpg",
                    Description = "Laptop học tập và văn phòng",
                    IsFeatured = true,
                    Price = 15990000,
                    Stock = 10,
                    CategoryId = categories["Laptop"]
                },

                new Product {
                    Name = "Laptop Dell Inspiron",
                    ImageUrl = "/images/products/dell.jpg",
                    Description = "Laptop đa dụng cho sinh viên",
                    IsFeatured = true,
                    Price = 18490000,
                    Stock = 8,
                    CategoryId = categories["Laptop"]
                },

                new Product {
                    Name = "Chuột Logitech M331",
                    ImageUrl = "/images/products/LogitechM331.jpg",
                    Description = "Chuột không dây êm ái",
                    Price = 390000,
                    Stock = 40,
                    CategoryId = categories["Chuột"]
                },

                new Product {
                    Name = "Bàn phím DareU EK87",
                    ImageUrl = "/images/products/DareU_EK87.jpg",
                    Description = "Bàn phím cơ TKL",
                    Price = 690000,
                    Stock = 20,
                    CategoryId = categories["Bàn phím"]
                },

                new Product {
                    Name = "Tai nghe Sony WH-CH520",
                    ImageUrl = "/images/products/SonyWH-CH520.jpg",
                    Description = "Tai nghe bluetooth pin lâu",
                    Price = 1290000,
                    Stock = 15,
                    CategoryId = categories["Tai nghe"]
                },

                new Product {
                    Name = "Màn hình LG 24MP400",
                    ImageUrl = "/images/products/lg.jpg",
                    Description = "Màn hình Full HD 24 inch",
                    IsFeatured = true,
                    Price = 2490000,
                    Stock = 12,
                    CategoryId = categories["Màn hình"]
                }
            };
            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }
    }
}
