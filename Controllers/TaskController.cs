using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly TaskService _taskService;

        public TasksController(TaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public ActionResult<List<TaskItem>> GetAll(string? search, string? prio, bool? status) =>
            _taskService.GetAll(search,prio,status);

        [HttpGet("{id}")]
        public ActionResult<TaskItem> GetById(int id)
        {
            var task = _taskService.GetById(id);
            return task is null ? NotFound() : task;
        }

        [HttpPost]
        public ActionResult<TaskItem> Create(TaskItem task)
        {
            var createdTask = _taskService.Create(task);
            return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TaskItem task)
        {
            var success = _taskService.Update(id, task);
            return success ? NoContent() : NotFound();
        }
        [HttpPut("changeStatus/{id}")]
        public IActionResult ChangeStatus(int id,[FromBody] bool status)
        {
            var success = _taskService.ChangeStatus(id, status);
            return success ? NoContent() : NotFound();
        }
        [HttpPut("changeListStatus")]
        public IActionResult ChangeListStatus([FromBody] List<changeListStatus> model)
        {
            var success = _taskService.ChangeListStatus(model);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _taskService.Delete(id);
            return success ? NoContent() : NotFound();
        }
    }
}
