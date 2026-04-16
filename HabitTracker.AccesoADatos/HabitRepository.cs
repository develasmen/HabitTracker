using HabitTracker.Abstracciones;
using HabitTracker.Abstracciones.DTOs;
using HabitTracker.Abstracciones.Modelos;
using MongoDB.Driver;

namespace HabitTracker.AccesoADatos
{
    public class HabitRepository : IHabitRepository
    {
        private readonly IMongoCollection<Habit> _collection;

        public HabitRepository(IMongoClient client, string databaseName)
        {
            var db = client.GetDatabase(databaseName);
            _collection = db.GetCollection<Habit>("habits");
        }

        public async Task<List<HabitResponseDTO>> ObtenerTodosAsync()
        {
            var habits = await _collection.Find(_ => true).ToListAsync();
            return habits.Select(MapearADTO).ToList();
        }

        public async Task<HabitResponseDTO?> ObtenerPorIdAsync(string id)
        {
            var habit = await _collection.Find(h => h.Id == id).FirstOrDefaultAsync();
            return habit == null ? null : MapearADTO(habit);
        }

        public async Task<HabitResponseDTO> CrearAsync(HabitCreateDTO dto)
        {
            var habit = new Habit
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Icono = dto.Icono,
                FechaCreacion = DateTime.UtcNow,
                Logs = new List<HabitLog>()
            };

            await _collection.InsertOneAsync(habit);
            return MapearADTO(habit);
        }

        public async Task EliminarAsync(string id)
        {
            await _collection.DeleteOneAsync(h => h.Id == id);
        }

        public async Task RegistrarLogAsync(LogCreateDTO dto)
        {
            var fechaSoloFecha = dto.Fecha.Date;

            var filter = Builders<Habit>.Filter.Eq(h => h.Id, dto.HabitId);
            var habit = await _collection.Find(filter).FirstOrDefaultAsync();

            if (habit == null) return;

            // Si ya existe un log para ese día, lo actualiza
            var logExistente = habit.Logs.FirstOrDefault(l => l.Fecha.Date == fechaSoloFecha);

            if (logExistente != null)
            {
                var update = Builders<Habit>.Update.Set(
                    h => h.Logs[-1].Completado,
                    dto.Completado
                );

                var arrayFilter = new[]
                {
                    new BsonDocumentArrayFilterDefinition<Habit>(
                        new MongoDB.Bson.BsonDocument("elem.fecha",
                            new MongoDB.Bson.BsonDocument("$gte",
                                new MongoDB.Bson.BsonDateTime(fechaSoloFecha))))
                };

                await _collection.UpdateOneAsync(
                    filter,
                    Builders<Habit>.Update.Set("logs.$[elem].completado", dto.Completado),
                    new UpdateOptions { ArrayFilters = arrayFilter }
                );
            }
            else
            {
                // Si no existe, agrega un log nuevo
                var nuevoLog = new HabitLog
                {
                    Fecha = fechaSoloFecha,
                    Completado = dto.Completado
                };

                var update = Builders<Habit>.Update.Push(h => h.Logs, nuevoLog);
                await _collection.UpdateOneAsync(filter, update);
            }
        }

        private HabitResponseDTO MapearADTO(Habit habit)
        {
            var hoy = DateTime.UtcNow.Date;
            var completadoHoy = habit.Logs.Any(l => l.Fecha.Date == hoy && l.Completado);

            // Calcula racha actual
            var racha = 0;
            var fechaCheck = hoy;

            while (true)
            {
                var log = habit.Logs.FirstOrDefault(l => l.Fecha.Date == fechaCheck && l.Completado);
                if (log == null) break;
                racha++;
                fechaCheck = fechaCheck.AddDays(-1);
            }

            return new HabitResponseDTO
            {
                Id = habit.Id!,
                Nombre = habit.Nombre,
                Descripcion = habit.Descripcion,
                Icono = habit.Icono,
                FechaCreacion = habit.FechaCreacion,
                CompletadoHoy = completadoHoy,
                RachaActual = racha
            };
        }
    }
}