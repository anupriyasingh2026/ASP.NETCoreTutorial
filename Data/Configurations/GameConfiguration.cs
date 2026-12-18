using Microsoft.EntityFrameworkCore;
using CoreTutorial.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoreTutorial.Data.Configurations;

public class GameConfiguration:IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
       /* builder.Property(g => g.Name)
            .IsRequired()
            .HasMaxLength(50);
        builder.Property(g => g.Genre)
            .IsRequired()
            .HasMaxLength(20);*/
        builder.Property(g => g.Price)
            .HasPrecision(5,2);
      /*  builder.Property(g => g.ReleaseDate)
            .HasColumnType("datetime2");
        builder.Property(g => g.ImageUri)
            .IsRequired()
            .HasMaxLength(100);*/
    }
}
