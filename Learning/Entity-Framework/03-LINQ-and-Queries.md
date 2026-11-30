# LINQ and Queries

EF Core builds an expression tree and translates supported parts to SQL. Where/OrderBy are deferred; enumeration or terminal operations execute the query.

```csharp
var rows = await db.Projects.Where(p => p.IsPublished)
 .OrderBy(p => p.Name).ToListAsync(token);
```

AnyAsync checks existence; CountAsync counts; FirstOrDefaultAsync returns first/default; SingleOrDefaultAsync expects at most one and fails if there are multiple. Use async I/O methods and pass cancellation tokens.

Keep IQueryable while composing server-side filters. ToListAsync materializes; subsequent operations run in memory. AsEnumerable changes subsequent LINQ to .NET. Filter/project before materializing. Provider translation and collation differ; inspect SQL for important queries.

**Mistakes:** early ToList, unstable pagination, assuming First enforces uniqueness.
**Exercise:** compose a filter/order/projection and point out execution.
**Interview:** IQueryable carries an expression for translation; IEnumerable operators run in .NET during enumeration.
**Recall:** [ ] Find execution boundary. [ ] Distinguish First, Single, Any, Count.