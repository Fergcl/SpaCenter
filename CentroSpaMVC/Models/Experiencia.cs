using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroSpaMVC.Models
{
    public class Experiencia
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string? Descripcion { get; set; } //Puede ser null

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La duración debe ser mayor que 0.")]
        public int Duracion { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El precio debe ser mayor que 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Required]
        public int NumeroMaximoPersonas { get; set; }

        //1 experiencia varias reservas
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    }
}
