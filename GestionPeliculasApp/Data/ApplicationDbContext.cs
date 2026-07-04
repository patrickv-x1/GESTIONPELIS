using GestionPeliculasApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionPeliculasApp.Data
{
    /// <summary>
    /// DbContext principal para la aplicación.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Pelicula> Peliculas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuraciones adicionales si se requieren.
            modelBuilder.Entity<Pelicula>().Property(p => p.Recaudacion).HasColumnType("decimal(18,2)");

            // Asegurar conversión entre el enum EstadoPelicula y su representación en la base de datos.
            // Algunas bases de datos pueden contener los valores como texto ("Activa", "Inactiva").
            // Para evitar InvalidCastException cuando la columna es texto, guardamos/ leemos el enum como string.
            modelBuilder.Entity<Pelicula>()
                .Property(p => p.Estado)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
        }
    }
}
