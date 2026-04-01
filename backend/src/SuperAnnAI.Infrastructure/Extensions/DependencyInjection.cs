using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SuperAnnAI.Infrastructure.Data;
using SuperAnnAI.Infrastructure.Persistence;
using SuperAnnAI.Application.Common.Interfaces;

namespace SuperAnnAI.Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SuperAnnDbContext>((serviceProvider, options) =>
            {
                var databaseOptions = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
                // options.UseSqlServer(databaseOptions.ConnectionString);
                options.UseInMemoryDatabase("SuperAnnAITestingDb");
            });

            services.AddScoped<ISuperAnnDbContext>(provider => provider.GetRequiredService<SuperAnnDbContext>());

            return services;
        }
    }
}
