using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventosDeportivos.API.Data;
using EventosDeportivos.API.Modelos;

namespace EventosDeportivos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public EventosController(ApplicationDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Eventos.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var e = await _db.Eventos.FindAsync(id);
            return e == null ? NotFound() : Ok(e);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Evento evento)
        {
            _db.Eventos.Add(evento);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = evento.EventoId }, evento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Evento evento)
        {
            if (id != evento.EventoId) return BadRequest();
            _db.Entry(evento).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.Eventos.FindAsync(id);
            if (e == null) return NotFound();
            _db.Eventos.Remove(e);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
