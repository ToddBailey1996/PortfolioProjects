# DTOs and Projections

Entities model persistence; DTOs define data crossing an API boundary. They reduce over-posting, avoid exposing persistence shape, and create stable contracts.

```csharp
var rows = await db.Projects.Where(p => p.IsPublished)
 .Select(p => new ProjectDto(p.Id, p.Name, p.Owner.DisplayName))
 .ToListAsync(token);
```
This lets the database select needed values. A scalar DTO projection is not tracked; entity instances included in projections can still be tracked.

Use request DTOs containing only editable fields, validate them, load the entity, and assign allowed properties. Represent optional relationships accurately. Mapping libraries can help but verify query translation; avoid loading full entity sets only to map in memory.

**Exercise:** create a list DTO and a separate update request.
**Interview:** DTOs define an intentional contract and reduce data transfer.
**Recall:** [ ] Entity vs DTO. [ ] Projection and over-posting.