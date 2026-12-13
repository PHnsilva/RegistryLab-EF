using Microsoft.EntityFrameworkCore;
using RegistryLab.EF.Api.Models;

namespace RegistryLab.EF.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(usuario => usuario.Email);
            entity.HasIndex(usuario => usuario.CodigoPessoa).IsUnique();
            entity.Property(usuario => usuario.Email).HasMaxLength(200);
            entity.Property(usuario => usuario.Nome).HasMaxLength(120).IsRequired();
            entity.Property(usuario => usuario.SenhaHash).HasMaxLength(512).IsRequired();
            entity.Property(usuario => usuario.CodigoPessoa).HasMaxLength(60).IsRequired();
            entity.Property(usuario => usuario.Sexo).HasMaxLength(20).IsRequired();
        });
    }
}
