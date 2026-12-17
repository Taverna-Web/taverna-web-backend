using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class CargoOrdemConfiguration : IEntityTypeConfiguration<CargoOrdem>
{
    public void Configure(EntityTypeBuilder<CargoOrdem> builder)
    {
        builder.HasKey(c => c.IdFicha);

        builder.Property(c => c.Classe).IsRequired();

        builder.Property(c => c.SubClasse).IsRequired();

        builder.Property(c => c.Origem).IsRequired();

        builder
            .HasOne<Ficha>()
            .WithOne()
            .HasForeignKey<CargoOrdem>(c => c.IdFicha)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
