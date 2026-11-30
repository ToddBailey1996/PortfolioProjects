# EF Core Interview Questions

Answer briefly, then add an example and trade-off.

## Fundamentals
**What is EF Core?** ORM translating supported .NET queries and changes through a provider.
**What does DbContext do?** Coordinates a unit of work, queries, tracking, and persistence.
**Is it thread-safe?** No.
**When does LINQ execute?** At enumeration/terminal methods such as ToListAsync or AnyAsync.

## Changes and relations
**What does Remove do?** Marks Deleted; SaveChanges issues delete.
**When AsNoTracking?** Read-only entity queries.
**How update disconnected input safely?** Load current row and assign permitted fields.
**FK vs navigation?** Stored scalar versus object reference/collection.
**Eager/explicit/lazy?** With query, deliberate later call, or access-triggered query.

## Queries
**N+1?** Parent query followed by per-parent related queries.
**Why DTO projection?** Stable API shape and only needed columns.
**Why order before paging?** Deterministic page membership.
**Offset vs keyset?** Page number convenience vs cursor-based sequential navigation.

## Reliability
**Migration?** Versioned schema operations from model.
**Why review?** Destructive changes may require data/release planning.
**Optimistic concurrency?** Version token detects another writer.
**SaveChanges transactional?** Relational providers normally wrap one save when supported.

## Testing/performance
**Why not only InMemory?** Does not reproduce relational constraints/provider translation.
**Investigate slow query?** Capture SQL, measure representative data, inspect DB plan, compare targeted changes.

## Practical challenge
Design a filtered, sorted, paged project API including owner name. Explain validation/limits, DTO projection, deterministic ordering, SQL inspection, provider-realistic tests.

## Recall
- [ ] Explain without memorized wording.
- [ ] Give examples and trade-offs.
- [ ] Distinguish EF from provider behavior.