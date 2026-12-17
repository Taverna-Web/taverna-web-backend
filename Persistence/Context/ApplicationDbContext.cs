using Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; } = null!;
    public DbSet<Ficha> Fichas { get; set; } = null!;
    public DbSet<CargoOrdem> CargosOrdem { get; set; } = null!;
    public DbSet<AtributosOrdem> AtributosOrdem { get; set; } = null!;
    public DbSet<PericiasOrdem> PericiasOrdem { get; set; } = null!;
    public DbSet<ElementosOrdem> ElementosOrdem { get; set; } = null!;
    public DbSet<SanidadeOrdem> SanidadeOrdem { get; set; } = null!;
    public DbSet<Poderes> Poderes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
