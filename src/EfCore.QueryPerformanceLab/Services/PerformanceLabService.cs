using System.Diagnostics;
using EfCore.QueryPerformanceLab.Data;
using EfCore.QueryPerformanceLab.Domain;
using EfCore.QueryPerformanceLab.Dtos;
using EfCore.QueryPerformanceLab.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace EfCore.QueryPerformanceLab.Services;

public sealed class PerformanceLabService
{
 private readonly AppDbContext _dbContext;
 private readonly QueryCaptureInterceptor _queryCapture;

 public PerformanceLabService(AppDbContext dbContext, QueryCaptureInterceptor queryCapture)
 {
 _dbContext = dbContext;
 _queryCapture = queryCapture;
 }

 public async Task<IReadOnlyList<OrderPreviewDto>> GetAvailableOrdersAsync(CancellationToken cancellationToken = default)
 {
 var previews = await _dbContext.Orders
 .AsNoTracking()
 .OrderBy(x => x.OrderNumber)
 .Select(x => new
 {
 x.OrderNumber,
 CustomerName = x.Customer.FullName,
 ItemsCount = x.Items.Count,
 PaymentsCount = x.Payments.Count,
 ShipmentsCount = x.Shipments.Count,
 AuditLogsCount = x.AuditLogs.Count
 })
 .ToListAsync(cancellationToken);

 return previews
 .Select(x => new OrderPreviewDto(
 x.OrderNumber,
 x.CustomerName,
 x.ItemsCount,
 x.PaymentsCount,
 x.ShipmentsCount,
 x.AuditLogsCount,
 EstimateJoinedRows(x.ItemsCount, x.PaymentsCount, x.ShipmentsCount, x.AuditLogsCount)))
 .ToList();
 }

 public async Task<LabRunDto> RunAllAsync(string orderNumber, CancellationToken cancellationToken = default)
 {
 var scenarios = new List<ScenarioResultDto>
 {
 await RunSingleCollectionIncludeAsync(orderNumber, cancellationToken),
 await RunMultipleCollectionIncludesAsSingleQueryAsync(orderNumber, cancellationToken),
 await RunMultipleCollectionIncludesAsSplitQueryAsync(orderNumber, cancellationToken),
 await RunProjectionSummaryAsync(orderNumber, cancellationToken)
 };

 return new LabRunDto(orderNumber, DateTime.UtcNow, scenarios);
 }

 public async Task<ScenarioResultDto> RunSingleCollectionIncludeAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();
 var stopwatch = Stopwatch.StartNew();

 var order = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Include(x => x.Customer)
 .Include(x => x.Items)
 .AsSingleQuery()
 .FirstOrDefaultAsync(cancellationToken);

 stopwatch.Stop();

 return BuildResult(
 scenario: "01 - Incluir con una colección",
 purpose: "Carga un pedido con su cliente y artículos. Normalmente este es un uso razonable de Include().",
 recommendation: "Utiliza Include() solo cuando realmente necesitas las entidades relacionadas y la cantidad de datos relacionados está controlada.",
 elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
 capture,
 sqlEndpoint: $"/lab/scenarios/single-include/{orderNumber}/sql",
 notes:
 [
 "Este escenario tiene una navegación de colección: Items.",
 "Una sola consulta SQL suele ser aceptable aquí porque no hay multiplicación de colecciones hermanas.",
 "Si este es un endpoint de solo lectura, AsNoTracking() evita el seguimiento de cambios innecesario."
 ],
 result: order is null ? null : OrderGraphDto.From(order));
 }

 public async Task<ScenarioResultDto> RunMultipleCollectionIncludesAsSingleQueryAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();
 var stopwatch = Stopwatch.StartNew();

 var order = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Include(x => x.Customer)
 .Include(x => x.Items)
 .Include(x => x.Payments)
 .Include(x => x.Shipments)
 .Include(x => x.AuditLogs)
 .AsSingleQuery()
 .FirstOrDefaultAsync(cancellationToken);

 stopwatch.Stop();

 return BuildResult(
 scenario: "02 - Múltiples Includes de colección como una sola consulta",
 purpose: "Carga un grafo de objetos grande usando una consulta SQL con varios LEFT JOINs.",
 recommendation: "Ten cuidado. Múltiples Includes de colecciones hermanas pueden generar explosión cartesiana y datos duplicados en la red.",
 elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
 capture,
 sqlEndpoint: $"/lab/scenarios/multiple-includes-single-query/{orderNumber}/sql",
 notes:
 [
 "Este es el escenario riesgoso: Items, Payments, Shipments y AuditLogs son colecciones hermanas.",
 "El grafo de objetos devuelto puede parecer correcto, pero la base de datos puede enviar un conjunto de filas intermedio mucho mayor.",
 "Para el pedido pesado, filas estimadas unidas = Items x Payments x Shipments x AuditLogs."
 ],
 result: order is null ? null : OrderGraphDto.From(order));
 }

 public async Task<ScenarioResultDto> RunMultipleCollectionIncludesAsSplitQueryAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();
 var stopwatch = Stopwatch.StartNew();

 var order = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Include(x => x.Customer)
 .Include(x => x.Items)
 .Include(x => x.Payments)
 .Include(x => x.Shipments)
 .Include(x => x.AuditLogs)
 .AsSplitQuery()
 .FirstOrDefaultAsync(cancellationToken);

 stopwatch.Stop();

 return BuildResult(
 scenario: "03 - Múltiples Includes de colección como consultas divididas",
 purpose: "Carga el mismo grafo de objetos, pero EF Core divide el trabajo en varias consultas SQL.",
 recommendation: "Utiliza AsSplitQuery() cuando múltiples Includes de colección crean una consulta única grande o riesgo de explosión cartesiana.",
 elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
 capture,
 sqlEndpoint: $"/lab/scenarios/multiple-includes-split-query/{orderNumber}/sql",
 notes:
 [
 "Las consultas divididas suelen reducir la duplicación de filas causada por múltiples JOINs de colección.",
 "La contrapartida es que EF Core envía más de un comando SQL a la base de datos.",
 "Para requisitos críticos de consistencia, considera las implicaciones de transacción/aislamiento al leer mediante múltiples comandos."
 ],
 result: order is null ? null : OrderGraphDto.From(order));
 }

 public async Task<ScenarioResultDto> RunProjectionSummaryAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();
 var stopwatch = Stopwatch.StartNew();

 var summary = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Select(x => new OrderSummaryDto(
 x.OrderNumber,
 x.Status,
 x.TotalAmount,
 x.Customer.FullName,
 x.Customer.Email,
 x.Customer.IsVip,
 x.Items.Count,
 x.Payments.Count,
 x.Shipments.Count,
 x.AuditLogs.Count,
 x.Payments
 .OrderByDescending(p => p.CreatedAtUtc)
 .Select(p => (PaymentStatus?)p.Status)
 .FirstOrDefault(),
 x.Shipments
 .OrderByDescending(s => s.CreatedAtUtc)
 .Select(s => (ShipmentStatus?)s.Status)
 .FirstOrDefault()))
 .FirstOrDefaultAsync(cancellationToken);

 stopwatch.Stop();

 return BuildResult(
 scenario: "04 - Proyección a modelo de lectura",
 purpose: "Devuelve solo los datos requeridos por la pantalla/respuesta API en vez de cargar todo el grafo de entidades.",
 recommendation: "Para respuestas de API de solo lectura, prefiere proyecciones cuando no necesitas modificar las entidades cargadas.",
 elapsedMilliseconds: stopwatch.ElapsedMilliseconds,
 capture,
 sqlEndpoint: $"/lab/scenarios/projection-summary/{orderNumber}/sql",
 notes:
 [
 "Este escenario no usa Include(). Solicita a la base de datos un modelo de lectura enfocado.",
 "Esto suele ser mejor para pantallas de lista, dashboards y respuestas de API.",
 "La proyección no reemplaza a Include(); es una decisión de diseño diferente cuando solo necesitas datos, no entidades."
 ],
 result: summary);
 }

 public async Task<string> GetSingleCollectionIncludeSqlAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();

 _ = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Include(x => x.Customer)
 .Include(x => x.Items)
 .AsSingleQuery()
 .FirstOrDefaultAsync(cancellationToken);

 return capture.GetFormattedSql();
 }

 public async Task<string> GetMultipleIncludesSingleQuerySqlAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();

 _ = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Include(x => x.Customer)
 .Include(x => x.Items)
 .Include(x => x.Payments)
 .Include(x => x.Shipments)
 .Include(x => x.AuditLogs)
 .AsSingleQuery()
 .FirstOrDefaultAsync(cancellationToken);

 return capture.GetFormattedSql();
 }

 public async Task<string> GetMultipleIncludesSplitQuerySqlAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();

 _ = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Include(x => x.Customer)
 .Include(x => x.Items)
 .Include(x => x.Payments)
 .Include(x => x.Shipments)
 .Include(x => x.AuditLogs)
 .AsSplitQuery()
 .FirstOrDefaultAsync(cancellationToken);

 return capture.GetFormattedSql();
 }

 public async Task<string> GetProjectionSummarySqlAsync(
 string orderNumber,
 CancellationToken cancellationToken = default)
 {
 using var capture = _queryCapture.BeginCapture();

 _ = await _dbContext.Orders
 .AsNoTracking()
 .Where(x => x.OrderNumber == orderNumber)
 .Select(x => new OrderSummaryDto(
 x.OrderNumber,
 x.Status,
 x.TotalAmount,
 x.Customer.FullName,
 x.Customer.Email,
 x.Customer.IsVip,
 x.Items.Count,
 x.Payments.Count,
 x.Shipments.Count,
 x.AuditLogs.Count,
 x.Payments
 .OrderByDescending(p => p.CreatedAtUtc)
 .Select(p => (PaymentStatus?)p.Status)
 .FirstOrDefault(),
 x.Shipments
 .OrderByDescending(s => s.CreatedAtUtc)
 .Select(s => (ShipmentStatus?)s.Status)
 .FirstOrDefault()))
 .FirstOrDefaultAsync(cancellationToken);

 return capture.GetFormattedSql();
 }

 private static ScenarioResultDto BuildResult(
 string scenario,
 string purpose,
 string recommendation,
 long elapsedMilliseconds,
 QueryCaptureSession capture,
 string sqlEndpoint,
 IReadOnlyList<string> notes,
 object? result)
 {
 return new ScenarioResultDto(
 scenario,
 purpose,
 recommendation,
 elapsedMilliseconds,
 capture.CommandCount,
 sqlEndpoint,
 notes,
 result);
 }

 private static int EstimateJoinedRows(params int[] collectionCounts)
 {
 var result =1;

 foreach (var count in collectionCounts)
 {
 result *= Math.Max(1, count);
 }

 return result;
 }
}