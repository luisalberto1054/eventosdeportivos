using Microsoft.EntityFrameworkCore;
using EventosDeportivos.API.Modelos;

namespace EventosDeportivos.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Participante> Participantes { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Evento>().ToTable("Eventos");
            modelBuilder.Entity<Participante>().ToTable("Participantes");
            modelBuilder.Entity<Inscripcion>().ToTable("Inscripciones");
        }
    }
}
