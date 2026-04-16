using HabitTracker.Abstracciones;
using HabitTracker.Abstracciones.DTOs;

namespace HabitTracker.LogicaDeNegocio
{
    public class HabitService
    {
        private readonly IHabitRepository _repository;

        public HabitService(IHabitRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<HabitResponseDTO>> ObtenerTodosAsync()
        {
            return await _repository.ObtenerTodosAsync();
        }

        public async Task<HabitResponseDTO?> ObtenerPorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("El ID no puede estar vacío.");

            return await _repository.ObtenerPorIdAsync(id);
        }

        public async Task<HabitResponseDTO> CrearAsync(HabitCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new ArgumentException("El nombre del hábito es obligatorio.");

            if (dto.Nombre.Length > 50)
                throw new ArgumentException("El nombre no puede superar los 50 caracteres.");

            return await _repository.CrearAsync(dto);
        }

        public async Task EliminarAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("El ID no puede estar vacío.");

            var habit = await _repository.ObtenerPorIdAsync(id);
            if (habit == null)
                throw new KeyNotFoundException("El hábito no existe.");

            await _repository.EliminarAsync(id);
        }

        public async Task RegistrarLogAsync(LogCreateDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.HabitId))
                throw new ArgumentException("El ID del hábito es obligatorio.");

            var habit = await _repository.ObtenerPorIdAsync(dto.HabitId);
            if (habit == null)
                throw new KeyNotFoundException("El hábito no existe.");

            await _repository.RegistrarLogAsync(dto);
        }
    }
}