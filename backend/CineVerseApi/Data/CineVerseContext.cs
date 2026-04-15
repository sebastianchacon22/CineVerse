using CineVerseApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CineVerseApi.Data;

public class CineVerseContext : DbContext
{
    public CineVerseContext(DbContextOptions<CineVerseContext> options) : base(options)
    {
    }

    public DbSet<Pelicula> Peliculas => Set<Pelicula>();
    public DbSet<Genero> Generos => Set<Genero>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genero>().ToTable("Generos");
        modelBuilder.Entity<Pelicula>().ToTable("Peliculas");
        modelBuilder.Entity<Usuario>().ToTable("Usuarios");

        modelBuilder.Entity<Pelicula>()
            .HasOne(p => p.Genero)
            .WithMany(g => g.Peliculas)
            .HasForeignKey(p => p.GeneroId);
    }
}
