# CRUD Operations

EF Core tracks entity state and persists changes on SaveChangesAsync.

Create: Add marks Added; insert occurs at save.
```csharp
var p = new Project { Name = input.Name, OwnerId = ownerId };
db.Projects.Add(p);
await db.SaveChangesAsync(token);
```

Read with the expected cardinality: SingleOrDefaultAsync for zero-or-one IDs, and handle missing data.

Update tracked data by loading and assigning permitted fields. For disconnected HTTP input, use a request DTO and explicitly copy allowed fields; blindly attaching or calling Update can mark all fields modified and overwrite data.

Delete: Remove marks Deleted; database delete occurs on save. Set-based ExecuteDeleteAsync may avoid loading entities where supported, but bypasses tracking and per-entity logic. Consider FKs and dependent rows.

**Mistakes:** forgetting SaveChanges, claiming success for a missing ID, trusting every posted field.
**Exercise:** implement create/update/delete with DTOs and not-found behavior.
**Interview:** Remove marks Deleted; SaveChanges persists it.
**Recall:** [ ] Explain Added/Modified/Deleted. [ ] Marking versus committing.