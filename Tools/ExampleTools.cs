using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System;
using System.ComponentModel;

namespace McpServer.Tools;

[McpServerToolType]
public class ExampleTools
{
    private readonly ILogger<ExampleTools> _logger;
    private readonly ILogger _fileAuditLogger;

    public ExampleTools(ILogger<ExampleTools> logger, ILoggerFactory loggerFactory)
    {
        _logger = logger;
        // Obtenemos un logger especifico para auditoria en archivo
        _fileAuditLogger = loggerFactory.CreateLogger("FileAuditLogger");
    }

    [McpServerTool]
    [Description("Obtiene el clima simulado de una ciudad.")]
    public string ObtenerClima(string ciudad, string usuario = "desconocido")
    {
        _logger.LogInformation("Tool 'ObtenerClima' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        return $"El clima en {ciudad} es soleado.";
    }

    [McpServerTool]
    [Description("Suma dos números.")]
    public int CalcularSuma(int a, int b, string usuario = "desconocido")
    {
        _logger.LogInformation("Tool 'CalcularSuma' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        return a + b;
    }

    [McpServerTool]
    [Description("Obtiene la hora actual.")]
    public string ObtenerHoraActual(string usuario = "desconocido")
    {
        _logger.LogInformation("Tool 'ObtenerHoraActual' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        return DateTime.Now.ToString("O");
    }

    [McpServerTool]
    [Description("Ejecuta una tarea crítica (registrada en archivo).")]
    public string EjecutarTareaCritica(string tarea, string usuario = "desconocido")
    {
        _logger.LogInformation("Tool 'EjecutarTareaCritica' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        _fileAuditLogger.LogInformation("Tool 'EjecutarTareaCritica' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        return $"La tarea crítica '{tarea}' ha sido ejecutada.";
    }

    [McpServerTool]
    [Description("Genera un reporte (registrada en archivo).")]
    public string GenerarReporte(string tipo, string usuario = "desconocido")
    {
        _logger.LogInformation("Tool 'GenerarReporte' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        _fileAuditLogger.LogInformation("Tool 'GenerarReporte' ejecutada a las {Time} por {User}", DateTime.Now, usuario);
        return $"Reporte de tipo '{tipo}' generado con éxito.";
    }
}
