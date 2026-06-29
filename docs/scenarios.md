# Scenarios

## 01 - Include with one collection

Endpoint:

```http
GET /lab/scenarios/single-include/ORD-HEAVY-001?includeSql=true
```

Purpose:

Shows a common and usually valid use of `Include()`.

## 02 - Multiple collection includes as single query

Endpoint:

```http
GET /lab/scenarios/multiple-includes-single-query/ORD-HEAVY-001?includeSql=true
```

Purpose:

Shows how a single query can become large when several sibling collections are included.

## 03 - Multiple collection includes as split query

Endpoint:

```http
GET /lab/scenarios/multiple-includes-split-query/ORD-HEAVY-001?includeSql=true
```

Purpose:

Shows how `AsSplitQuery()` changes the SQL strategy.

## 04 - Projection to read model

Endpoint:

```http
GET /lab/scenarios/projection-summary/ORD-HEAVY-001?includeSql=true
```

Purpose:

Shows an alternative for read-only API responses.
