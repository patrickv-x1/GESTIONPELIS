using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionPeliculasApp.Models
{
    public enum EstadoPelicula
    {
        Activa,
        Inactiva
    }

    /// <summary>
    /// Representa una película en la aplicación.
    /// </summary>
    public class Pelicula
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [Range(1888, 2100, ErrorMessage = "Ingrese un año válido.")]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Género")]
        public string Genero { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "La recaudación debe ser un número positivo.")]
        [Display(Name = "Recaudación")]
        public decimal Recaudacion { get; set; }

        [Required]
        [Display(Name = "Director")]
        public string Director { get; set; } = string.Empty;

        [Display(Name = "Duración (min)")]
        public int? DuracionMinutos { get; set; }

        [DataType(DataType.MultilineText)]
        [Display(Name = "Sinopsis")]
        public string? Sinopsis { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de estreno")]
        public DateTime? FechaEstreno { get; set; }

        [Required]
        [Display(Name = "Estado")]
        public EstadoPelicula Estado { get; set; } = EstadoPelicula.Activa;

        [Display(Name = "Imagen URL")]
        public string? ImagenUrl { get; set; }
    }
}
