using System.ComponentModel.DataAnnotations;

namespace turnerito_mvc.Models
{
    public class Turno
    {
        public int Id { get; set; }
        [Required (ErrorMessage = "El campo 'Fecha y Hora' es obligatorio.")]
        public DateTime FechaHora { get; set; }
        [Display(Name = "Nombre Completo")]
        [Required (ErrorMessage = "El campo 'Nombre' es obligatorio.")]
        [MaxLength(250, ErrorMessage = "El campo 'Nombre' no puede exceder los 50 caracteres.")]
        public string ClienteNombre  { get; set; }
       
        [Required (ErrorMessage = "El campo 'Teléfono' es obligatorio.")]
        [MaxLength(20, ErrorMessage = "El campo 'Teléfono' no puede exceder los 20 caracteres.")]
        [Phone(ErrorMessage = "El campo 'Teléfono' debe ser un número de teléfono válido.")]
        public string ClienteTelefono { get; set; }
        public int? ServicioId { get; set; }
        public Servicio? Servicio { get; set; }
        public string? ProfesionalId { get; set; }
        public Profesional? Profesional { get; set; }
    }
}
