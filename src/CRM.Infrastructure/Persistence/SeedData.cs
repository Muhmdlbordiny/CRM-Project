using CRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CRM.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task SeedRolesAsync(CrmDbContext context)
    {
        if (await context.Roles.AnyAsync())
            return;

        var roles = new[]
        {
            new Role { Id = Guid.NewGuid(), Name = "Admin", Description = "Administrator Role" },
            new Role { Id = Guid.NewGuid(), Name = "Manager", Description = "Manager Role" },
            new Role { Id = Guid.NewGuid(), Name = "Sales", Description = "Sales Role" },
            new Role { Id = Guid.NewGuid(), Name = "Support", Description = "Support Role" }
        };

        await context.Roles.AddRangeAsync(roles);
        await context.SaveChangesAsync();
    }

    public static async Task SeedDefaultAdminAsync(CrmDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Email == "admin@crm.com"))
            return;

        var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        if (adminRole == null)
            return;

        // Hash password: Admin@123
        // في Production استخدم BCrypt
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes("Admin@123"));
        var passwordHash = Convert.ToBase64String(hashedBytes);

        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            UserName = "admin",
            Email = "admin@crm.com",
            PasswordHash = passwordHash,
            FirstName = "Admin",
            LastName = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await context.Users.AddAsync(adminUser);
        await context.SaveChangesAsync();

        var userRole = new UserRole
        {
            UserId = adminUser.Id,
            RoleId = adminRole.Id
        };

        await context.UserRoles.AddAsync(userRole);
        await context.SaveChangesAsync();
    }
}
