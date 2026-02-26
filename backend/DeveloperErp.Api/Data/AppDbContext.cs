using DeveloperErp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeveloperErp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ExecutionPackage> ExecutionPackages => Set<ExecutionPackage>();
    public DbSet<ArchitectureElement> ArchitectureElements => Set<ArchitectureElement>();
    public DbSet<ArchitectureRelationship> ArchitectureRelationships => Set<ArchitectureRelationship>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExecutionPackage>()
            .HasOne(x => x.РодительскийЕр)
            .WithMany(x => x.ДочерниеЕр)
            .HasForeignKey(x => x.РодительскийЕрId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExecutionPackage>()
            .Property(x => x.ПроцентнаяСтавка)
            .HasPrecision(5, 2);

        modelBuilder.Entity<ExecutionPackage>()
            .Property(x => x.ПлановаяСумма)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ExecutionPackage>()
            .Property(x => x.ФактическаяСумма)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ExecutionPackage>()
            .Property(x => x.ВлияниеНаДенежныйПоток)
            .HasPrecision(18, 2);
    }
}
