namespace DotnetBackend.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await AuthorizationSeeder.SeedAsync(context);
    }
}