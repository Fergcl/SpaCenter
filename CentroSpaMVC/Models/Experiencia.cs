using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CentroSpaMVC.Models
{
    public class Experiencia
    {
        [Required] //Es un int nunca es null, es 0 por defecto. Sobran.
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La duración debe ser mayor que 0.")]
        [Display(Name = "Duración")]
        public int Duracion { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "El precio debe ser 0 o mayor que 0.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "El número de personas ha de ser mínimo 1.")]
        [Display(Name = "Máximo de personas")]
        public int NumeroMaximoPersonas { get; set; }

        //1 experiencia varias reservas
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    }
}
