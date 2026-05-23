using Microsoft.AspNetCore.Mvc;

namespace TaskManagerApi.Controllers;

/// <summary>
/// Controller for managing tasks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    /// <summary>
    /// Retrieves all tasks.
    /// </summary>
    /// <returns>List of all tasks.</returns>
    [HttpGet]
    public IActionResult GetAll()
    {
        // Returns a hardcoded list of tasks
        return Ok(new[] {
            new { Id = 1, Title = "Buy groceries", IsComplete = false },
            new { Id = 2, Title = "Walk the dog",  IsComplete = true  }
        });
    }

    /// <summary>
    /// Retrieves a task by its id.
    /// </summary>
    /// <param name="id">The id of the task.</param>
    /// <returns>The task matching the provided id.</returns>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        // Returns a sample task with specified id
        return Ok(new { Id = id, Title = "Sample task", IsComplete = false });
    }

    /// <summary>
    /// Creates a new task.
    /// </summary>
    /// <param name="task">The task to create.</param>
    /// <returns>The created task with a location header.</returns>
    [HttpPost]
    public IActionResult Create([FromBody] object task)
    {
        // Returns a 201 Created response with the created task
        return CreatedAtAction(nameof(GetById), new { id = 1 }, task);
    }

    /// <summary>
    /// Updates an existing task.
    /// </summary>
    /// <param name="id">The id of the task to update.</param>
    /// <param name="task">The updated task.</param>
    /// <returns>No content.</returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] object task)
    {
        // Returns a 204 No Content response on successful update
        return NoContent();
    }

    /// <summary>
    /// Deletes a task.
    /// </summary>
    /// <param name="id">The id of the task to delete.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        // Returns a 204 No Content response on successful deletion
        return NoContent();
    }
}