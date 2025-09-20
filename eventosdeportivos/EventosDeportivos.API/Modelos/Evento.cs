using System.ComponentModel.DataAnnotations;

namespace EventosDeportivos.API.Modelos
{
    public class Evento
    {
        [Key]
        public int EventoId { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string? Ubicacion { get; set; }
        public string? Descripcion { get; set; }
    }
}
