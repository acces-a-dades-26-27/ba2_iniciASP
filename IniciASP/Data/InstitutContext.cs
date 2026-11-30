using Microsoft.EntityFrameworkCore;

namespace InstitutApp;

public class InstitutContext : DbContext
{
    // ASP.NET crea el context i li passa les opcions de AddDbContext (Program.cs)
    public InstitutContext(DbContextOptions<InstitutContext> options) : base(options) { }

    public DbSet<Professor> Professor { get; set; }
    public DbSet<Modul> Modul { get; set; }
    public DbSet<Grup> Grup { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Professor N:M Modul
        modelBuilder.Entity<Professor>()
            .HasMany(p => p.Moduls)
            .WithMany(m => m.Professors)
            .UsingEntity(j => j.ToTable("Imparteix"));

        // Grup N:M Modul
        modelBuilder.Entity<Grup>()
            .HasMany(g => g.Moduls)
            .WithMany(m => m.Grups)
            .UsingEntity(j => j.ToTable("Cursa"));

        // Grup 1:1 Professor (tutor). FK TutorID a Grup, única i opcional
        modelBuilder.Entity<Grup>()
            .HasOne(g => g.Tutor)
            .WithOne(p => p.GrupTutoritzat)
            .HasForeignKey<Grup>("TutorID")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
