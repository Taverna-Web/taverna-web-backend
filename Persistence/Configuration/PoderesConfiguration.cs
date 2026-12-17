using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class PoderesConfiguration : IEntityTypeConfiguration<Poderes>
{
    public void Configure(EntityTypeBuilder<Poderes> builder)
    {
        builder.HasKey(p => p.IdPoder);

        builder.Property(p => p.IdFicha).IsRequired();

        builder.Property(p => p.Nome).IsRequired().HasMaxLength(100);

        builder.Property(p => p.Magia).IsRequired();

        builder.Property(p => p.NivelPoder).IsRequired(false);

        builder.Property(p => p.CustoEnergia).IsRequired(false);

        builder.Property(p => p.Descricao).IsRequired(false).HasMaxLength(1000);

        builder
            .HasOne<Ficha>()
            .WithMany()
            .HasForeignKey(p => p.IdFicha)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
