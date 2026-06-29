using System.Text.Json.Serialization;
using EfCore.QueryPerformanceLab.Data;
using EfCore.QueryPerformanceLab.Infrastructure;
using EfCore.QueryPerformanceLab.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
 options.SerializerOptions.WriteIndented = true;
 options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
 options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
 options.SwaggerDoc("v1", new()
 {
 Title = "Laboratorio de Rendimiento de Consultas EF Core",
 Version = "v1",
 Description = "Laboratorio práctico para comparar Include(), AsSingleQuery(), AsSplitQuery() y proyecciones a DTO en EF Core."
 });
});

builder.Services.AddSingleton<QueryCaptureInterceptor>();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
 var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
 ?? "Data Source=efcore_query_lab.db";

 options
 .UseSqlite(connectionString)
 .EnableDetailedErrors()
 .EnableSensitiveDataLogging(builder.Environment.IsDevelopment())
 .AddInterceptors(serviceProvider.GetRequiredService<QueryCaptureInterceptor>());
});

builder.Services.AddScoped<PerformanceLabService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
 app.UseSwagger();

 app.UseSwaggerUI(options =>
 {
 options.SwaggerEndpoint("/swagger/v1/swagger.json", "Laboratorio de Rendimiento de Consultas EF Core v1");
 options.RoutePrefix = "swagger";
 });
}

if (app.Configuration.GetValue("EfCoreLab:AutoMigrateAndSeedOnStartup", true))
{
 await using var scope = app.Services.CreateAsyncScope();
 var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

 await dbContext.Database.MigrateAsync();
 await SeedData.SeedAsync(dbContext);
}

app.MapGet("/", () => Results.Ok(new
{
 Name = "Laboratorio de Rendimiento de Consultas EF Core",
 Description = "Un laboratorio práctico para comparar Include(), AsSingleQuery(), AsSplitQuery() y proyecciones a DTO en EF Core.",
 Swagger = "GET /swagger",
 UsefulEndpoints = new[]
 {
 "GET /lab/orders",
 "GET /lab/run/ORD-HEAVY-001",
 "GET /lab/scenarios/single-include/ORD-HEAVY-001",
 "GET /lab/scenarios/multiple-includes-single-query/ORD-HEAVY-001",
 "GET /lab/scenarios/multiple-includes-split-query/ORD-HEAVY-001",
 "GET /lab/scenarios/projection-summary/ORD-HEAVY-001",
 "GET /lab/scenarios/single-include/ORD-HEAVY-001/sql",
 "GET /lab/scenarios/multiple-includes-single-query/ORD-HEAVY-001/sql",
 "GET /lab/scenarios/multiple-includes-split-query/ORD-HEAVY-001/sql",
 "GET /lab/scenarios/projection-summary/ORD-HEAVY-001/sql"
 }
}))
.WithName("Home")
.WithTags("Info")
.WithSummary("Muestra los endpoints disponibles.");

var lab = app.MapGroup("/lab")
 .WithTags("Laboratorio");

lab.MapGet("/orders", async (PerformanceLabService service, CancellationToken cancellationToken) =>
{
 var orders = await service.GetAvailableOrdersAsync(cancellationToken);
 return Results.Ok(orders);
})
.WithName("GetAvailableOrders")
.WithSummary("Obtiene los pedidos de ejemplo disponibles.")
.WithDescription("Devuelve los pedidos de ejemplo disponibles para ejecutar los escenarios de rendimiento de consultas de EF Core.");

lab.MapGet("/run/{orderNumber}", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var result = await service.RunAllAsync(orderNumber, cancellationToken);
 return Results.Ok(result);
})
.WithName("RunAllScenarios")
.WithSummary("Ejecuta todos los escenarios de consulta de EF Core.")
.WithDescription("Compara Include(), múltiples Includes, AsSplitQuery() y proyección a DTO para el pedido seleccionado.");

lab.MapGet("/scenarios/single-include/{orderNumber}", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var result = await service.RunSingleCollectionIncludeAsync(orderNumber, cancellationToken);
 return Results.Ok(result);
})
.WithName("RunSingleIncludeScenario")
.WithSummary("Ejecuta el escenario simple de Include().")
.WithDescription("Carga un pedido con cliente y una colección usando Include().");

lab.MapGet("/scenarios/multiple-includes-single-query/{orderNumber}", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var result = await service.RunMultipleCollectionIncludesAsSingleQueryAsync(orderNumber, cancellationToken);
 return Results.Ok(result);
})
.WithName("RunMultipleIncludesSingleQueryScenario")
.WithSummary("Ejecuta múltiples Includes como una sola consulta SQL.")
.WithDescription("Carga varias colecciones hermanas usando Include() y AsSingleQuery(). Útil para observar el riesgo de explosión cartesiana.");

lab.MapGet("/scenarios/multiple-includes-split-query/{orderNumber}", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var result = await service.RunMultipleCollectionIncludesAsSplitQueryAsync(orderNumber, cancellationToken);
 return Results.Ok(result);
})
.WithName("RunMultipleIncludesSplitQueryScenario")
.WithSummary("Ejecuta múltiples Includes usando AsSplitQuery().")
.WithDescription("Carga el mismo grafo usando consultas divididas para evitar un gran JOIN entre colecciones hermanas.");

lab.MapGet("/scenarios/projection-summary/{orderNumber}", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var result = await service.RunProjectionSummaryAsync(orderNumber, cancellationToken);
 return Results.Ok(result);
})
.WithName("RunProjectionScenario")
.WithSummary("Ejecuta el escenario de proyección/modelo de lectura.")
.WithDescription("Devuelve solo los datos requeridos por la respuesta, sin cargar todo el grafo de entidades.");

lab.MapGet("/scenarios/single-include/{orderNumber}/sql", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var sql = await service.GetSingleCollectionIncludeSqlAsync(orderNumber, cancellationToken);
 return Results.Text(sql, "text/plain; charset=utf-8");
})
.WithTags("SQL")
.WithName("GetSingleIncludeSql")
.WithSummary("Devuelve el SQL formateado para el escenario simple de Include().");

lab.MapGet("/scenarios/multiple-includes-single-query/{orderNumber}/sql", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var sql = await service.GetMultipleIncludesSingleQuerySqlAsync(orderNumber, cancellationToken);
 return Results.Text(sql, "text/plain; charset=utf-8");
})
.WithTags("SQL")
.WithName("GetMultipleIncludesSingleQuerySql")
.WithSummary("Devuelve el SQL formateado para múltiples Includes como una sola consulta.");

lab.MapGet("/scenarios/multiple-includes-split-query/{orderNumber}/sql", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var sql = await service.GetMultipleIncludesSplitQuerySqlAsync(orderNumber, cancellationToken);
 return Results.Text(sql, "text/plain; charset=utf-8");
})
.WithTags("SQL")
.WithName("GetMultipleIncludesSplitQuerySql")
.WithSummary("Devuelve el SQL formateado para múltiples Includes usando AsSplitQuery().");

lab.MapGet("/scenarios/projection-summary/{orderNumber}/sql", async (
 string orderNumber,
 PerformanceLabService service,
 CancellationToken cancellationToken) =>
{
 var sql = await service.GetProjectionSummarySqlAsync(orderNumber, cancellationToken);
 return Results.Text(sql, "text/plain; charset=utf-8");
})
.WithTags("SQL")
.WithName("GetProjectionSummarySql")
.WithSummary("Devuelve el SQL formateado para el escenario de proyección/modelo de lectura.");

app.Run();