using System;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Представляет проект.
/// </summary>
public class Project
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Code { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// Представляет задачу проекта.
/// </summary>
public class WorkTask
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public bool IsActive { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }
}

/// <summary>
/// Представляет проводку времени.
/// </summary>
public class TimeRecord
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public required string Description { get; set; }

    public int WorkTaskId { get; set; }
    public WorkTask? WorkTask { get; set; }
}

/// <summary>
/// Контекст базы данных.
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// Инициализирует контекст.
    /// </summary>
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
        // Создает БД при старте программы.
        Database.EnsureCreated();
    }

    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<WorkTask> WorkTasks { get; set; } = null!;
    public DbSet<TimeRecord> TimeRecords { get; set; } = null!;
}