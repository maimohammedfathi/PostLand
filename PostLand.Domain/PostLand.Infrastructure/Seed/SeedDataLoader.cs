using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PostLand.Domain;

namespace PostLandInfrastructure.Seed
{
    public static class SeedDataLoader
    {
        public static void SeedData(this ModelBuilder modelBuilder)
        {
            // SeedData.json is embedded in the assembly, so it is found on any machine.
            using var stream = typeof(SeedDataLoader).Assembly.GetManifestResourceStream("SeedData.json")
                ?? throw new InvalidOperationException("The embedded SeedData.json file was not found.");
            using var reader = new StreamReader(stream);
            var seedData = JsonConvert.DeserializeObject<SeedData>(reader.ReadToEnd());

            modelBuilder.Entity<Category>().HasData(seedData.Categories);
            modelBuilder.Entity<Post>().HasData(seedData.Posts);
        }
    }
}
