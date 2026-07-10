using System;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

// Тип не очевиден, пишем явно.
WebApplicationBuilder builder =
    WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Настраиваем Swagger для чтения XML-комментариев.
builder.Services.AddSwaggerGen(options =>
{
    // Тип не очевиден, пишем явно.
    Assembly assembly = Assembly.GetExecutingAssembly();
    AssemblyName asmName = assembly.GetName();

    // Тип очевиден (интерполяция).
    var xmlFile = $"{asmName.Name}.xml";

    string xmlPath = Path.Combine(
        AppContext.BaseDirectory,
        xmlFile);

    options.IncludeXmlComments(xmlPath);
});

// Настраиваем SQLite для локальной БД.
builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlite(
        "Data Source=tracker.db"));

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();