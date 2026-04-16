using HabitTracker.Abstracciones.DTOs;
using HabitTracker.LogicaDeNegocio;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HabitsController : ControllerBase
    {
        private readonly HabitService _service;

        public HabitsController(HabitService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var habits = await _service.ObtenerTodosAsync();
            return Ok(habits);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(string id)
        {
            var habit = await _service.ObtenerPorIdAsync(id);
            if (habit == null) return NotFound();
            return Ok(habit);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] HabitCreateDTO dto)
        {
            try
            {
                var habit = await _service.CrearAsync(dto);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = habit.Id }, habit);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(string id)
        {
            try
            {
                await _service.EliminarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("log")]
        public async Task<IActionResult> RegistrarLog([FromBody] LogCreateDTO dto)
        {
            try
            {
                await _service.RegistrarLogAsync(dto);
                return Ok();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}