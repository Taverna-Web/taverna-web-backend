using Domain.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configuration;

public class ElementosOrdemConfiguration : IEntityTypeConfiguration<ElementosOrdem>
{
    public void Configure(EntityTypeBuilder<ElementosOrdem> builder)
    {
        builder.HasKey(e => e.IdPoder);

        builder.Property(e => e.Elemento).IsRequired();

        builder
            .HasOne<Poderes>()
            .WithOne()
            .HasForeignKey<ElementosOrdem>(e => e.IdPoder)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
