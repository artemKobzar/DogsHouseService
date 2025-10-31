using DogsHouseService.Contracts;
using DogsHouseService.Services;
using Microsoft.EntityFrameworkCore;

namespace DogsHouseService.Data
{
    public static class ServicesRegistration
    {
        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<DogsHouseServiceDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("SqlDbConnection"));
                options.EnableSensitiveDataLogging(true);
            }, ServiceLifetime.Scoped);
            services.AddScoped<IDogService, DogService>();

            return services;
        }
    }
}
