using Microsoft.AspNetCore.Mvc;
using ProyectoElectiva2.Interface;
using ProyectoElectiva2.Models;

namespace ProyectoElectiva2.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TareasController : ControllerBase
    {
        private readonly ITaskServices _taskServices;

        public TareasController(ITaskServices taskServices)
        {
            _taskServices = taskServices;
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskModel model)
        {
            if (model == null)
                return BadRequest("El cuerpo de la solicitud no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(model.Title))
                return BadRequest("El título es obligatorio.");

            // Ensure IsCompleted has a default value (false) if not provided
            // model.IsCompleted = model.IsCompleted; // bool defaults to false

            _taskServices.AddTask(model);

            // Return 201 Created with location header
            return CreatedAtAction(nameof(GetTask), new { id = model.Id }, model);
        }

        [HttpGet("{id}")]
        public IActionResult GetTask(int id)
        {
            var task = _taskServices.GetTask(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var tasks = _taskServices.GetAllTasks();
            return Ok(tasks);
        }

        // PUT: api/tareas/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, [FromBody] TaskModel model)
        {
            if (model == null || model.Id != id)
                return BadRequest("Datos inválidos o ID no coincide.");

            var existingTask = _taskServices.GetTask(id);
            if (existingTask == null)
                return NotFound($"No se encontró la tarea con ID {id}.");

            _taskServices.UpdateTask(model);
            return Ok(new { message = "Tarea actualizada correctamente", task = model });
        }

        // DELETE: api/tareas/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id)
        {
            var existingTask = _taskServices.GetTask(id);
            if (existingTask == null)
                return NotFound($"No se encontró la tarea con ID {id}.");

            _taskServices.DeleteTask(id);
            return Ok(new { message = $"Tarea con ID {id} eliminada correctamente" });
        }

        // PATCH: api/tareas/{id}/completar
        [HttpPatch("{id}/completar")]
        public IActionResult MarkAsCompleted(int id)
        {
            var task = _taskServices.GetTask(id);
            if (task == null)
                return NotFound($"No se encontró la tarea con ID {id}.");

            _taskServices.MarkAsCompleted(id);
            return Ok(new { message = "Tarea marcada como completada", task = task });
        }

        // copia de seguridad en github 03
    }
}
