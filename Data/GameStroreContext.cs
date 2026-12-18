using CoreTutorial.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CoreTutorial.Data;

public class GameStroreContext : DbContext
{
    public GameStroreContext(DbContextOptions<GameStroreContext> options) : base(options)
    {
    }
    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        //base.OnModelCreating(modelBuilder);
        //modelBuilder.ApplyConfiguration(new Configurations.GameConfiguration());
    }

}
