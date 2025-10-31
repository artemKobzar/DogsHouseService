using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DogsHouseService.Data
{
    public class DogsHouseServiceDbContextFactory: IDesignTimeDbContextFactory<DogsHouseServiceDbContext>
    {
        public DogsHouseServiceDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();
            var builder = new DbContextOptionsBuilder<DogsHouseServiceDbContext>();
            var connectionString = configuration.GetConnectionString("SQLDbConnection");

            builder.UseSqlServer(connectionString);

            return new DogsHouseServiceDbContext(builder.Options);
        }
    }
}
