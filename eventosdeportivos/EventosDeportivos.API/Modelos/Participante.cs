using System.ComponentModel.DataAnnotations;

namespace EventosDeportivos.API.Modelos
{
    public class Participante
    {
        [Key]
        public int ParticipanteId { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Apellido { get; set; } = string.Empty;
        [EmailAddress]
        public string? Email { get; set; }
        public string? Telefono { get; set; }
    }
}
