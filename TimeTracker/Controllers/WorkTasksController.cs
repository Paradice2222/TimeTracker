using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class WorkTasksController : ControllerBase
{
    private AppDbContext _context;

    public WorkTasksController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получает список всех задач.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Тип не очевиден, пишем явно.
        object tasks = await _context.WorkTasks
            .ToListAsync()
            .ConfigureAwait(false);

        return Ok(tasks);
    }

    /// <summary>
    /// Создает новую задачу.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        WorkTask task)
    {
        _context.WorkTasks.Add(task);

        await _context.SaveChangesAsync()
            .ConfigureAwait(false);

        return Ok(task);
    }
}