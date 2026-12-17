using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class FichaConfiguration : IEntityTypeConfiguration<Ficha>
{
    public void Configure(EntityTypeBuilder<Ficha> builder)
    {
        builder.HasKey(f => f.IdFicha);

        builder.Property(f => f.IdUsuario).IsRequired();

        builder.Property(f => f.NomePersonagem).IsRequired().HasMaxLength(100);

        builder.Property(f => f.Vida).IsRequired();

        builder.Property(f => f.MaximoVida).IsRequired();

        builder.Property(f => f.Energia).IsRequired();

        builder.Property(f => f.MaximoEnergia).IsRequired();

        builder.Property(f => f.Nivel).IsRequired();

        builder.Property(f => f.Experiencia).IsRequired(false);

        builder.Property(f => f.CriadoEm).IsRequired().HasDefaultValueSql("GETUTCDATE()");

        builder
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(f => f.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
