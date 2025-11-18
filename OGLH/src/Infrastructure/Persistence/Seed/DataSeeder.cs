using System;
using System.Threading.Tasks;

namespace OGLH.Infrastructure.Persistence.Seed
{
    // Minimal data seeder stub. The previous implementation referenced many domain properties
    // that have been refactored to have private setters or different types. To keep the
    // infrastructure project compiling during ongoing refactors, make this a no-op seeder.
    public class DataSeeder
    {
        public DataSeeder() { }

        public Task SeedAsync() => Task.CompletedTask;
    }
}