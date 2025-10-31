using DogsHouseService.Model;
using Microsoft.EntityFrameworkCore;

namespace DogsHouseService.Data
{
    public class DogsHouseServiceDbContext: DbContext
    {
        public DbSet<Dog> Dogs {  get; set; }
        public DogsHouseServiceDbContext(DbContextOptions<DogsHouseServiceDbContext> options):base(options) 
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DogsHouseServiceDbContext).Assembly);
        }
    }
}
