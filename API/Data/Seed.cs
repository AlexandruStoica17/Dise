using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class Seed
{
    public static async Task SeedUSers(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        if (await userManager.Users.AnyAsync()) return;

        var userData = await File.ReadAllTextAsync("Data/UserSeedData.json");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var users = JsonSerializer.Deserialize<List<AppUser>>(userData, options);

        if (users == null) return;

        var roles = new List<AppRole>
        {
            new() {Name = "Member"},
            new() {Name = "Admin"},
            new() {Name = "Moderator"}
        };

        foreach (var role in roles)
        {
            await roleManager.CreateAsync(role);
        }

        foreach (var user in users)
        {
            user.Photos.First().IsApproved = true;
            user.UserName = user.UserName!.ToLower();
            await userManager.CreateAsync(user, "Pa$$w0rd");
            await userManager.AddToRoleAsync(user, "Member");
        }
        var admin = new AppUser
        {
            UserName = "admin",
            KnownAs = "admin",
            UserType = "",
            Gender = "",
            City = "",
            Country = "",

        };

        await userManager.CreateAsync(admin, "Pa$$w0rd");
        await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]);

    }

    public static async Task SeedProducts(DataContext context)
    {
        if (await context.CosmeticProducts.AnyAsync()) return; // dacă există deja produse, nu facem nimic

        var productData = await File.ReadAllTextAsync("Data/ProductSeedData.json");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var products = JsonSerializer.Deserialize<List<CosmeticProduct>>(productData, options);

        if (products == null) return;

        await context.CosmeticProducts.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }

    public static async Task SeedIngredients(DataContext context)
    {
        if (await context.Ingredients.AnyAsync()) return;

        var ingredientData = await File.ReadAllTextAsync("Data/IngredientSeedData.json");
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var ingredients = JsonSerializer.Deserialize<List<Ingredient>>(ingredientData, options);

        if (ingredients == null) return;

        await context.Ingredients.AddRangeAsync(ingredients);
        await context.SaveChangesAsync();
    }

public static async Task SeedBlogPosts(DataContext context)
{
    if (await context.BlogPosts.AnyAsync()) return;

    var blogData = await File.ReadAllTextAsync("Data/BlogSeedData.json");
    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    var blogPosts = JsonSerializer.Deserialize<List<BlogPost>>(blogData, options);

    if (blogPosts == null) return;

    await context.BlogPosts.AddRangeAsync(blogPosts);
    await context.SaveChangesAsync();
}
}
