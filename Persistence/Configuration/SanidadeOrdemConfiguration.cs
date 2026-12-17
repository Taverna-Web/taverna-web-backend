using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class SanidadeOrdemConfiguration : IEntityTypeConfiguration<SanidadeOrdem>
{
    public void Configure(EntityTypeBuilder<SanidadeOrdem> builder)
    {
        builder.HasKey(s => s.IdFicha);

        builder.Property(s => s.Sanidade).IsRequired();

        builder.Property(s => s.MaximoSanidade).IsRequired();

        builder
            .HasOne<Ficha>()
            .WithOne()
            .HasForeignKey<SanidadeOrdem>(s => s.IdFicha)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
