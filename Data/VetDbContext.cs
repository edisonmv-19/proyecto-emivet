using Microsoft.EntityFrameworkCore;
using VetManagerAPI.Models;

namespace VetManagerAPI.Data;

public class VetDbContext(DbContextOptions<VetDbContext> options) : DbContext(options)
{
    public DbSet<Propietario>    Propietarios => Set<Propietario>();
    public DbSet<Mascota>        Mascotas     => Set<Mascota>();
    public DbSet<Usuario>        Usuarios     => Set<Usuario>();
    public DbSet<ConsultaClinica> Consultas   => Set<ConsultaClinica>();
    public DbSet<ArchivoMascota> Archivos     => Set<ArchivoMascota>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Username).IsUnique();

        modelBuilder.Entity<Propietario>()
            .HasIndex(p => p.Cedula).IsUnique();

        modelBuilder.Entity<Mascota>()
            .HasOne(m => m.Propietario)
            .WithMany(p => p.Mascotas)
            .HasForeignKey(m => m.PropietarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ConsultaClinica>()
            .HasOne(c => c.Mascota)
            .WithMany(m => m.Consultas)
            .HasForeignKey(c => c.MascotaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ConsultaClinica>()
            .HasOne(c => c.Veterinario)
            .WithMany()
            .HasForeignKey(c => c.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ArchivoMascota>()
            .HasOne(a => a.Mascota)
            .WithMany(m => m.Archivos)
            .HasForeignKey(a => a.MascotaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ArchivoMascota>()
            .HasOne(a => a.Consulta)
            .WithMany(c => c.Archivos)
            .HasForeignKey(a => a.ConsultaId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<ArchivoMascota>()
            .HasOne(a => a.Usuario)
            .WithMany()
            .HasForeignKey(a => a.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
