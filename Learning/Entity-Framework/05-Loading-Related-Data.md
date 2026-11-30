# Loading Related Data

Navigation properties do not mean related rows are loaded.

**Eager:** Include/ThenInclude loads with query.
```csharp
var p = await db.Projects.Include(x => x.Owner)
 .SingleOrDefaultAsync(x => x.Id == id, token);
```
**Explicit:** call Entry(...).Collection(...).LoadAsync later; visible extra round trip.
**Lazy:** configured navigation access triggers hidden query; can cause N+1 and unpredictable serialization.

For API responses, DTO projection often fetches just the required columns. Multiple collection Includes may duplicate joined rows; split queries trade extra round trips for reduced duplication. Inspect SQL and consistency needs.

**Exercise:** compare Include with a DTO projection and count queries.
**Interview:** N+1 is one parent query plus a related query per parent; use projection or intentional eager loading.
**Recall:** [ ] Compare eager/explicit/lazy. [ ] Spot N+1 and over-fetching.