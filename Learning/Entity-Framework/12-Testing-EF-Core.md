# Testing EF Core

Unit tests isolate application logic; integration tests exercise provider mapping, translation, constraints, and transactions. Prefer production provider for provider-dependent behavior. SQLite is relational but differs from SQL Server/PostgreSQL; EF InMemory does not reproduce relational semantics.

Use an isolated database/schema, apply migrations or deliberately create schema, seed needed data, and clean up. Avoid shared mutable state across parallel tests.
```csharp
[Fact]
public async Task AddProject_Persists()
{
 await using var db = CreateTestContext();
 db.Projects.Add(new Project { Name = "Demo" });
 await db.SaveChangesAsync();
 Assert.Equal(1, await db.Projects.CountAsync());
}
```
Use a fresh context when proving persistence. Assert observable behavior and constraints, not EF internals. Mocked DbSet commonly runs LINQ-to-Objects and does not validate translation.

**Exercise:** insert/save, read with fresh context, test a relationship constraint.
**Interview:** production provider gives fidelity for its SQL/constraints.
**Recall:** [ ] Unit vs integration. [ ] Limits of substitute providers.