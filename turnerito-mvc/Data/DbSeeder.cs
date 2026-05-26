using turnerito_mvc.Models;

namespace turnerito_mvc.Data
{
    public static class DbSeeder
    {
        public static void Seed(TurneritoDbContext context)
        {
            context.Database.EnsureCreated();
            if (context.Servicios.Any())
            {
                return;   // La base de datos ya fue poblada (seeded). Salimos del método.
            }

            // 2. Si estaba vacía, creamos la lista de servicios (Fijate que no le pongo ID)
            var serviciosIniciales = new List<Servicio>
        {
            new Servicio { Nombre = "Perfilado de Cejas"},
            new Servicio { Nombre = "Lifting de Pestañas"},
            new Servicio { Nombre = "Extensiones Clásicas"},
            new Servicio { Nombre = "Volumen Ruso"},
            new Servicio { Nombre = "Laminado de Cejas"},
            new Servicio { Nombre = "Service Pestañas"}
        };

            // 3. Los agregamos al contexto y guardamos
            context.Servicios.AddRange(serviciosIniciales);
            context.SaveChanges();

        }

    }
}
