namespace turnerito_mvc.Models
{
    public class AgendaViewModel
    {
        public string Vista { get; set; } = "dia";
        public DateTime FechaReferencia { get; set; }
        public DateTime InicioPeriodo { get; set; }
        public DateTime FinPeriodo { get; set; }
        public IReadOnlyList<Turno> Turnos { get; set; } = Array.Empty<Turno>();
    }
}
