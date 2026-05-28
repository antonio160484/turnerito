using turnerito_mvc.Models;

namespace turnerito_mvc.Data
{
    public static class DbSeeder
    {
        public static void Seed(TurneritoDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Servicios.Any())
            {
                var serviciosIniciales = new List<Servicio>
                {
                    new Servicio { Nombre = "Perfilado de Cejas" },
                    new Servicio { Nombre = "Lifting de Pestañas" },
                    new Servicio { Nombre = "Extensiones Clásicas" },
                    new Servicio { Nombre = "Volumen Ruso" },
                    new Servicio { Nombre = "Laminado de Cejas" },
                    new Servicio { Nombre = "Service Pestañas" }
                };

                context.Servicios.AddRange(serviciosIniciales);
                context.SaveChanges();
            }

            if (!context.HorariosAtencion.Any())
            {
                var horariosAtencionIniciales = new List<HorarioAtencion>
                {
                    new HorarioAtencion { Dia = DayOfWeek.Monday, HoraInicio = new TimeSpan(9, 0, 0), HoraFin = new TimeSpan(18, 0, 0), DuracionTurno = 60 },
                    new HorarioAtencion { Dia = DayOfWeek.Tuesday, HoraInicio = new TimeSpan(9, 0, 0), HoraFin = new TimeSpan(18, 0, 0), DuracionTurno = 60 },
                    new HorarioAtencion { Dia = DayOfWeek.Wednesday, HoraInicio = new TimeSpan(9, 0, 0), HoraFin = new TimeSpan(18, 0, 0), DuracionTurno = 60 },
                    new HorarioAtencion { Dia = DayOfWeek.Thursday, HoraInicio = new TimeSpan(9, 0, 0), HoraFin = new TimeSpan(18, 0, 0), DuracionTurno = 60 },
                    new HorarioAtencion { Dia = DayOfWeek.Friday, HoraInicio = new TimeSpan(9, 0, 0), HoraFin = new TimeSpan(18, 0, 0), DuracionTurno = 60 }
                };

                context.HorariosAtencion.AddRange(horariosAtencionIniciales);
                context.SaveChanges();
            }
        }
    }
}
