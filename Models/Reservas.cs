
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaReservaciones.Models
{
    public class Reservacion
    {
        [Key]
        public int ReservacionId { get; set; }

        [Required]
        [Display(Name = "Evento")]

        public int EventoId { get; set; }

        [Required]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required]
        [Display(Name = "Fecha de Reservacion")]
        public DateTime FechaReservacion { get; set; } = DateTime.Now;

        [ForeignKey("EventoId")]
        public Eventos? Evento { get; set; }

        [ForeignKey("ClienteId")]
        public Clientes? Cliente { get; set; }
    }
}