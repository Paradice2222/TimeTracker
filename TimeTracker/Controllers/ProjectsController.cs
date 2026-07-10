using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private AppDbContext _context;

    public ProjectsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Получает список всех проектов.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // Тип не очевиден, пишем явно.
        object projects = await _context.Projects
            .ToListAsync()
            .ConfigureAwait(false);

        return Ok(projects);
    }

    /// <summary>
    /// Создает новый проект.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        Project project)
    {
        _context.Projects.Add(project);

        await _context.SaveChangesAsync()
            .ConfigureAwait(false);

        return Ok(project);
    }
}