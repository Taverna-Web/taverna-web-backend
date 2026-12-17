using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class AtributosOrdemConfiguration : IEntityTypeConfiguration<AtributosOrdem>
{
    public void Configure(EntityTypeBuilder<AtributosOrdem> builder)
    {
        builder.HasKey(a => a.IdFicha);

        builder.Property(a => a.Agilidade).IsRequired();

        builder.Property(a => a.Forca).IsRequired();

        builder.Property(a => a.Vigor).IsRequired();

        builder.Property(a => a.Inteligencia).IsRequired();

        builder.Property(a => a.Presenca).IsRequired();

        builder
            .HasOne<Ficha>()
            .WithOne()
            .HasForeignKey<AtributosOrdem>(a => a.IdFicha)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
