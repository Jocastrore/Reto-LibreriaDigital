using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibreriaDigitalApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string Autor { get; set; } = string.Empty;

        public int AnoPublicacion { get; set; }

        public string? ImagenPortada { get; set; }

        [Range(1, 5)]
        public int? Calificacion { get; set; }

        public string? Resena { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}