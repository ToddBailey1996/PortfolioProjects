# Tracking and Performance

Tracking queries retain entities and original values in DbContext; EF detects edits and saves them. For read-only entities, consider:
```csharp
var rows = await db.Projects.AsNoTracking()
 .Where(p => p.IsPublished).ToListAsync(token);
```
No-tracking edits are not automatically persisted. Tracking queries provide identity resolution; AsNoTrackingWithIdentityResolution deduplicates graph references without attaching results.

Common costs: N+1 round trips, over-fetching columns/entities, unbounded result sets, repeated saves in loops. Filter, project, paginate, inspect query counts, and measure realistic workloads before adding compiled queries or pooling.

**Exercise:** compare tracking, no-tracking, DTO projection on representative data.
**Interview:** N+1 means one collection query plus per-item related queries.
**Recall:** [ ] Explain tracking/identity resolution. [ ] Identify evidence before tuning.