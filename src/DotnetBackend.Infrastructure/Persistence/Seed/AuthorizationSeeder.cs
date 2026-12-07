using DotnetBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DotnetBackend.Infrastructure.Persistence.Seed;

public static class AuthorizationSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // 1. Define permissions
        var permissions = new Dictionary<string, string>
        {
            ["Product.View"] = "View products",
            ["Product.Create"] = "Create products",
            ["Product.Update"] = "Update products",
            ["Product.Delete"] = "Delete products",
            ["Order.Create"] = "Create orders",
            ["Order.ViewOwn"] = "View own orders"
        };

        // 2. Create missing permissions
        foreach (var item in permissions)
        {
            var exists = await context.Permissions
                .AnyAsync(x => x.Name == item.Key);

            if (!exists)
            {
                context.Permissions.Add(
                    new Permission(item.Key, item.Value)
                );
            }
        }

        await context.SaveChangesAsync();

        // 3. Define role permissions
        var rolePermissions = new Dictionary<string, string[]>
        {
            ["Admin"] = permissions.Keys.ToArray(),

            ["Customer"] =
            [
                "Product.View",
                "Order.Create",
                "Order.ViewOwn"
            ]
        };

        // 4. Assign permissions to roles
        foreach (var item in rolePermissions)
        {
            var role = await context.Roles
                .Include(x => x.RolePermissions)
                .FirstOrDefaultAsync(x => x.Name == item.Key);

            if (role is null)
                throw new InvalidOperationException(
                    $"Role '{item.Key}' was not found."
                );

            var assignedIds = role.RolePermissions
                .Select(x => x.PermissionId)
                .ToHashSet();

            foreach (var permissionName in item.Value)
            {
                var permission = await context.Permissions
                    .FirstAsync(x => x.Name == permissionName);

                if (assignedIds.Add(permission.Id))
                {
                    context.RolePermissions.Add(
                        new RolePermission(role.Id, permission.Id)
                    );
                }
            }
        }

        await context.SaveChangesAsync();
    }
}