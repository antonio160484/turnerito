using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace turnerito_mvc.Models
{
    public class HorarioAtencion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo 'Día' es obligatorio.")]
        public DayOfWeek Dia { get; set; }

        [NotMapped]
        [Display(Name = "Día")]
        public string DiaEnCastellano => Dia switch
        {
            DayOfWeek.Monday => "Lunes",
            DayOfWeek.Tuesday => "Martes",
            DayOfWeek.Wednesday => "Miércoles",
            DayOfWeek.Thursday => "Jueves",
            DayOfWeek.Friday => "Viernes",
            DayOfWeek.Saturday => "Sábado",
            DayOfWeek.Sunday => "Domingo",
            _ => Dia.ToString()
        };

        [Required(ErrorMessage = "El campo 'Hora de Inicio' es obligatorio.")]
        public TimeSpan HoraInicio { get; set; }

        [Required(ErrorMessage = "El campo 'Hora de Fin' es obligatorio.")]
        public TimeSpan HoraFin { get; set; }

        [Required(ErrorMessage = "El campo 'Duración del Turno' es obligatorio.")]
        [Range(1, 1440, ErrorMessage = "La duración del turno debe ser mayor a 0 minutos.")]
        public int DuracionTurno { get; set; }

        public string? ProfesionalId { get; set; }
        public Profesional? Profesional { get; set; }
    }
}
