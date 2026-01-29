using Microsoft.AspNetCore.Mvc;
using ProyectoElectiva2.Interface;
using ProyectoElectiva2.Models;

namespace ProyectoElectiva2.Controllers
{
    [ApiController]
    [Route("api/tareas")]
    public class TareasController : ControllerBase
    {
        private readonly ITaskServices _taskService;

        public TareasController(ITaskServices taskService)
        {
            _taskService = taskService;
        }

        [HttpPost]
        public IActionResult CrearTarea([FromBody] TaskModel model)
        {
            if (model == null) return BadRequest();
            // ensure default state
            model.IsCompleted = model.IsCompleted;
            _taskService.AddTask(model);
            return CreatedAtAction(nameof(ObtenerTarea), new { id = model.Id }, model);
        }

        [HttpGet]
        public IActionResult ObtenerTareas()
        {
            var tareas = _taskService.GetAllTasks();
            return Ok(tareas);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerTarea(int id)
        {
            var tarea = _taskService.GetTask(id);
            if (tarea == null) return NotFound();
            return Ok(tarea);
        }

        [HttpPut("{id}")]
        public IActionResult EditarTarea(int id, [FromBody] TaskModel model)
        {
            if (model == null) return BadRequest();
            var existing = _taskService.GetTask(id);
            if (existing == null) return NotFound();
            // update fields
            existing.Title = model.Title;
            existing.Description = model.Description;
            _taskService.UpsateTask(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult EliminarTarea(int id)
        {
            var existing = _taskService.GetTask(id);
            if (existing == null) return NotFound();
            _taskService.DeleteTask(id);
            return NoContent();
        }

        [HttpPatch("{id}/completar")]
        public IActionResult CompletarTarea(int id)
        {
            var existing = _taskService.GetTask(id);
            if (existing == null) return NotFound();
            _taskService.CompletarTarea(id);
            return NoContent();
        }
    }
}
