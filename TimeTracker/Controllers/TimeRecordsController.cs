using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class TimeRecordsController : ControllerBase
{
    private AppDbContext _context;

    public TimeRecordsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Создает новую проводку.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        TimeRecord record)
    {
        // Тип не очевиден.
        WorkTask? task = await _context.WorkTasks
            .FindAsync(record.WorkTaskId)
            .ConfigureAwait(false);

        if ((task == null) || !task.IsActive)
        {
            return BadRequest(
                "Задача не найдена или неактивна.");
        }

        // Грузим в память, т.к. SQLite не умеет Sum(decimal).
        List<TimeRecord> dailyRecords = await _context
            .TimeRecords
            .Where(r => r.Date.Date == record.Date.Date)
            .ToListAsync()
            .ConfigureAwait(false);

        // Тип не очевиден (вызов метода).
        decimal dailyHours = dailyRecords
            .Sum(r => r.Hours);

        if ((dailyHours + record.Hours) > 24m)
        {
            return BadRequest(
                "Максимум 24 часа в день.");
        }

        _context.TimeRecords.Add(record);

        await _context.SaveChangesAsync()
            .ConfigureAwait(false);

        return Ok(record);
    }

    /// <summary>
    /// Получает отчет за день со стикером.
    /// </summary>
    [HttpGet("report")]
    public async Task<IActionResult> GetReport(
        DateTime date)
    {
        // Выгружаем записи за день.
        List<TimeRecord> dailyRecords = await _context
            .TimeRecords
            .Where(r => r.Date.Date == date.Date)
            .ToListAsync()
            .ConfigureAwait(false);

        // Считаем сумму в памяти.
        decimal hours = dailyRecords.Sum(r => r.Hours);

        // Тип очевиден (литерал).
        var sticker = "Зеленый";

        if (hours < 8m)
        {
            sticker = "Желтый";
        }
        else if (hours > 8m)
        {
            sticker = "Красный";
        }

        // Тип очевиден (new).
        var result = new
        {
            Date = date,
            TotalHours = hours,
            Sticker = sticker
        };

        return Ok(result);
    }
}