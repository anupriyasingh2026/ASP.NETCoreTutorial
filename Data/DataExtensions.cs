using CoreTutorial.InMemGamesRepository;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace CoreTutorial.Data
{
    public static class DataExtensions
    {
        public static async Task  InitializeDBAsync(this IServiceProvider services)
        {
            // automatically apply migrations to the database when the application starts. This is done by creating a scope for the application services,
            // getting an instance of the GameStroreContext from the service provider, and calling the Migrate method on the Database property of the context.
            // This will apply any pending migrations to the database, creating or updating tables as necessary.
            using var scope = services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<GameStroreContext>();
            await dbContext.Database.MigrateAsync();
            
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            var connString = configuration.GetConnectionString("GameStoreContext");
            services.AddSqlServer< GameStroreContext > (connString)
                .AddScoped<IGamesRepository, EntityFrameworkGamesRepository>();
            return services;
        }
    }
}
