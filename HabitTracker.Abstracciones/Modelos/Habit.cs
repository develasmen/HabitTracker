using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace HabitTracker.Abstracciones.Modelos
{
    public class Habit
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [BsonElement("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [BsonElement("icono")]
        public string Icono { get; set; } = "⭐";

        [BsonElement("fechaCreacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        [BsonElement("logs")]
        public List<HabitLog> Logs { get; set; } = new();
    }

    public class HabitLog
    {
        [BsonElement("fecha")]
        public DateTime Fecha { get; set; }

        [BsonElement("completado")]
        public bool Completado { get; set; }
    }
}