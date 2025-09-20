using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventosDeportivos.API.Modelos
{
    public class Inscripcion
    {
        [Key]
        public int InscripcionId { get; set; }
        public int EventoId { get; set; }
        [ForeignKey("EventoId")]
        public Evento? Evento { get; set; }
        public int ParticipanteId { get; set; }
        [ForeignKey("ParticipanteId")]
        public Participante? Participante { get; set; }
        public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;
    }
}
