namespace HabitTracker.Abstracciones.DTOs
{
    public class HabitCreateDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Icono { get; set; } = "⭐";
    }

    public class HabitResponseDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Icono { get; set; } = "⭐";
        public DateTime FechaCreacion { get; set; }
        public bool CompletadoHoy { get; set; }
        public int RachaActual { get; set; }
    }

    public class LogCreateDTO
    {
        public string HabitId { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public bool Completado { get; set; }
    }
}