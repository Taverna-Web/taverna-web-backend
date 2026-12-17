using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class PericiasOrdemConfiguration : IEntityTypeConfiguration<PericiasOrdem>
{
    public void Configure(EntityTypeBuilder<PericiasOrdem> builder)
    {
        builder.ToTable(
            "PericiasOrdem",
            t => t.HasCheckConstraint("CK_PericiasOrdem_Valor", "[Valor] IN (0, 5, 10, 15)")
        );

        builder.HasKey(p => new { p.IdFicha, p.Pericia });

        builder.Property(p => p.Pericia).IsRequired();

        builder.Property(p => p.Valor).IsRequired().HasDefaultValue(0);

        builder.Property(p => p.Bonus).IsRequired().HasDefaultValue(0);

        builder
            .HasOne<Ficha>()
            .WithMany()
            .HasForeignKey(p => p.IdFicha)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
