using Microsoft.AspNetCore.Identity;
using turnerito_mvc.Models;

namespace turnerito_mvc.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<TurneritoDbContext>();
            var userManager = services.GetRequiredService<UserManager<Profesional>>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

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
                await context.SaveChangesAsync();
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
                await context.SaveChangesAsync();
            }

            const string adminRole = "Admin";
            const string adminUserName = "admin";

            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(adminRole));
                EnsureSucceeded(roleResult, "crear el rol Admin");
            }

            var admin = await userManager.FindByNameAsync(adminUserName);
            if (admin == null)
            {
                admin = new Profesional
                {
                    UserName = adminUserName,
                    Nombre = "Administrador",
                    Apellido = "Sistema"
                };

                var userResult = await userManager.CreateAsync(admin, "admin.123");
                EnsureSucceeded(userResult, "crear el usuario administrador");
            }

            if (!await userManager.IsInRoleAsync(admin, adminRole))
            {
                var addRoleResult = await userManager.AddToRoleAsync(admin, adminRole);
                EnsureSucceeded(addRoleResult, "asignar el rol Admin");
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (result.Succeeded)
            {
                return;
            }

            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"No se pudo {operation}: {errors}");
        }
    }
}
