using HabitTracker.Abstracciones.DTOs;

namespace HabitTracker.Abstracciones
{
    public interface IHabitRepository
    {
        Task<List<HabitResponseDTO>> ObtenerTodosAsync();
        Task<HabitResponseDTO?> ObtenerPorIdAsync(string id);
        Task<HabitResponseDTO> CrearAsync(HabitCreateDTO dto);
        Task EliminarAsync(string id);
        Task RegistrarLogAsync(LogCreateDTO dto);
    }
}