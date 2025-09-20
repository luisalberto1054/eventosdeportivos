using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventosDeportivos.API.Data;
using EventosDeportivos.API.Modelos;

namespace EventosDeportivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public ParticipantesController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Participantes.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _db.Participantes.FindAsync(id);
            return p == null ? NotFound() : Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Participante participante)
        {
            _db.Participantes.Add(participante);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = participante.ParticipanteId }, participante);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Participante participante)
        {
            if (id != participante.ParticipanteId) return BadRequest();
            _db.Entry(participante).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _db.Participantes.FindAsync(id);
            if (p == null) return NotFound();
            _db.Participantes.Remove(p);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
