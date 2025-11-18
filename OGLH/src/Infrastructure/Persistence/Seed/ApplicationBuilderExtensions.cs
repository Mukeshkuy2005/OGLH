using Microsoft.Extensions.DependencyInjection;

namespace OGLH.Infrastructure.Persistence.Seed
{
    public static class ServiceProviderSeedExtensions
    {
        // Extension method on IServiceProvider to avoid requiring AspNetCore dependencies in the Infrastructure project
        public static async Task SeedDataAsync(this IServiceProvider provider)
        {
            using var scope = provider.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
            await seeder.SeedAsync();
        }
    }
}