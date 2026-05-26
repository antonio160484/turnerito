using turnerito_mvc.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace turnerito_mvc.Data
{
    public class TurneritoDbContext : IdentityDbContext<Profesional>
    {
        public TurneritoDbContext(DbContextOptions<TurneritoDbContext> options) : base(options)
        {
        }
        public DbSet<Turno> Turnos { get; set; }
        public DbSet<HorarioAtencion> HorariosAtencion { get; set; }  
        public DbSet<Servicio> Servicios { get; set; }
    }

}
