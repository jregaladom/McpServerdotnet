using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using ModelContextProtocol.Server;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

var builder = WebApplication.CreateBuilder(args);

// Configuracion de Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    // 1. Console sink (en formato JSON) para TODOS los logs
    .WriteTo.Console(new CompactJsonFormatter())
    // 2. File sink EXCLUSIVAMENTE para FileAuditLogger (en formato JSON)
    .WriteTo.Logger(lc => lc
        .Filter.ByIncludingOnly(e => 
            e.Properties.TryGetValue("SourceContext", out var sc) && 
            sc.ToString().Contains("FileAuditLogger"))
        .WriteTo.File(new CompactJsonFormatter(), "logs/mcp-execution.log", rollingInterval: RollingInterval.Day)
    )
    .CreateLogger();

builder.Host.UseSerilog();

// Configurar MCP
builder.Services.AddMcpServer(options => {
    options.ServerInfo = new() { Name = "DotNet10McpServer", Version = "1.0.0" };
})
.WithHttpTransport()
.WithToolsFromAssembly(typeof(Program).Assembly);

var app = builder.Build();

app.MapMcp("/api/mcp");

// ENDPOINTS DE PRUEBA (5 en total)

// Endpoint 1: Sólo consola
app.MapGet("/api/estado", (ILogger<Program> logger) => {
    logger.LogInformation("Endpoint estado consultado");
    return Results.Ok(new { estado = "Activo" });
});

// Endpoint 2: Sólo consola
app.MapPost("/api/procesar", (ILogger<Program> logger) => {
    logger.LogInformation("Endpoint procesar ejecutado");
    return Results.Ok(new { mensaje = "Procesado correctamente" });
});

// Endpoint 3: Consola y Archivo
app.MapGet("/api/saludo", (string nombre, ILoggerFactory loggerFactory) => {
    var consoleLogger = loggerFactory.CreateLogger<Program>();
    var fileLogger = loggerFactory.CreateLogger("FileAuditLogger");
    
    consoleLogger.LogInformation("Ejecutando endpoint saludo");
    fileLogger.LogInformation("{@LogEntry}", new { 
        Endpoint = "/api/saludo", 
        Parametros = new { nombre }, 
        Timestamp = DateTime.UtcNow 
    });

    return Results.Ok(new { saludo = $"Hola {nombre}" });
});

// Endpoint 4: Consola y Archivo
app.MapPost("/api/calcular", (int multiplicador, ILoggerFactory loggerFactory) => {
    var consoleLogger = loggerFactory.CreateLogger<Program>();
    var fileLogger = loggerFactory.CreateLogger("FileAuditLogger");
    
    consoleLogger.LogInformation("Ejecutando endpoint calcular");
    fileLogger.LogInformation("{@LogEntry}", new { 
        Endpoint = "/api/calcular", 
        Parametros = new { multiplicador }, 
        Timestamp = DateTime.UtcNow 
    });

    return Results.Ok(new { resultado = multiplicador * 2 });
});

// Endpoint 5: Consola y Archivo
app.MapGet("/api/info", (int id, ILoggerFactory loggerFactory) => {
    var consoleLogger = loggerFactory.CreateLogger<Program>();
    var fileLogger = loggerFactory.CreateLogger("FileAuditLogger");
    
    consoleLogger.LogInformation("Ejecutando endpoint info");
    fileLogger.LogInformation("{@LogEntry}", new { 
        Endpoint = "/api/info", 
        Parametros = new { id }, 
        Timestamp = DateTime.UtcNow 
    });

    return Results.Ok(new { info = $"Datos para el ID {id}" });
});

app.Run();
