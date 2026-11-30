# Advanced Queries

Compose filters in SQL; whitelist user-selectable sort fields. Use a stable order, ending with a unique key.

Offset pagination supports page numbers:
```csharp
var page = await query.OrderBy(p => p.Name).ThenBy(p => p.Id)
 .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(token);
```
Validate page and cap size. Deep offsets can be expensive and data can shift between requests. Keyset pagination uses last sort values as a cursor; efficient for sequential browsing, not arbitrary page jumps.

Use database aggregates rather than loading rows to count/sum. Provider translation, collation, and case sensitivity matter for search. Never concatenate untrusted input into SQL.

**Exercise:** add search, whitelisted sort, stable order, bounded pagination.
**Interview:** offset is convenient for numbered pages; keyset scales for sequential navigation.
**Recall:** [ ] Compare offset/keyset. [ ] Explain ordering before paging.