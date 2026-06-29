# Include() vs AsSplitQuery()

## The problem

When you load a parent entity with multiple sibling collections, a single SQL query may create a cartesian explosion.

Example domain:

```text
Order
 ├── Items
 ├── Payments
 ├── Shipments
 └── AuditLogs
```

If one order has:

- 12 items
- 4 payments
- 3 shipments
- 25 audit logs

A single query with multiple joins can produce an intermediate result close to:

```text
12 x 4 x 3 x 25 = 3600 rows
```

The final entity graph is correct, but the database and network did more work than expected.

## Include() is not the enemy

`Include()` is useful when you really need related entities.

Good example:

```csharp
var order = await dbContext.Orders
    .Include(x => x.Customer)
    .Include(x => x.Items)
    .FirstOrDefaultAsync(x => x.OrderNumber == orderNumber);
```

That is usually reasonable: one reference and one collection.

## Risky example

```csharp
var order = await dbContext.Orders
    .Include(x => x.Customer)
    .Include(x => x.Items)
    .Include(x => x.Payments)
    .Include(x => x.Shipments)
    .Include(x => x.AuditLogs)
    .AsSingleQuery()
    .FirstOrDefaultAsync(x => x.OrderNumber == orderNumber);
```

This can be risky because it loads several sibling collections in one query.

## Split query

```csharp
var order = await dbContext.Orders
    .Include(x => x.Customer)
    .Include(x => x.Items)
    .Include(x => x.Payments)
    .Include(x => x.Shipments)
    .Include(x => x.AuditLogs)
    .AsSplitQuery()
    .FirstOrDefaultAsync(x => x.OrderNumber == orderNumber);
```

This avoids the large single join query by issuing multiple SQL commands.

## Trade-offs

`AsSplitQuery()` can help, but it is not always better.

Pros:

- Reduces cartesian explosion risk.
- Reduces duplicated data across rows.
- Often easier for the database optimizer.

Cons:

- Sends more SQL commands.
- Can add more roundtrips.
- Can have consistency implications if data changes between commands.

## Projection

For read-only screens, you may not need `Include()` at all.

```csharp
var summary = await dbContext.Orders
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
        x.Payments.OrderByDescending(p => p.CreatedAtUtc).Select(p => p.Status).FirstOrDefault(),
        x.Shipments.OrderByDescending(s => s.CreatedAtUtc).Select(s => s.Status).FirstOrDefault()))
    .FirstOrDefaultAsync();
```

This returns a focused read model instead of a full entity graph.
