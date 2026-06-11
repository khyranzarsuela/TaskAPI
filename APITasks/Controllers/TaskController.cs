using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using taskManagementAppService;
using taskManagementModels;
using APITasks.Models;

namespace WebAPITasks.Controllers
{
    [Route("api/Tasks")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly taskAppService _appservice;

        public TaskController()
        {
            _appservice = new taskAppService();
        }

        //Get all taksss
        [HttpGet]
        public ActionResult<IEnumerable<taskItem>> GetAllTasks()
        {
            var tasks = _appservice.GetTasks();
            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult CreateTask([FromBody] TaskViewModel tasks)
        {
            if (tasks == null)
            {
                return BadRequest("Task data is required.");
            }

            var newTask = new taskItem
            {
                TaskId = Guid.NewGuid(),
                TaskName = tasks.TaskName,
                IsCompleted = tasks.IsCompleted
            };

            _appservice.AddTask(newTask);

            return Ok(newTask);
        }

        [HttpPatch("{id:guid}")]
        public IActionResult UpdateTask(Guid id, [FromBody] TaskViewModel taskitem)
        {
            if (taskitem == null)
            {
                return BadRequest("Task data is required.");
            }

            var existingTask = _appservice.GetTasks().FirstOrDefault(t => t.TaskId == id);

            if (existingTask == null)
            {
                return NotFound();
            }

            _appservice.EditTask(id, taskitem.TaskName);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteAccount(Guid id)
        {
            var existingTasks = _appservice.GetTasks();

            if (existingTasks == null)
            {
                return NotFound();
            }

            _appservice.DeleteTask(id);

            return NoContent();
        }




    }
}