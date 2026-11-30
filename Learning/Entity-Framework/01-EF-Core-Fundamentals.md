# EF Core Fundamentals

EF Core is an ORM: it maps .NET objects to database structures and translates supported LINQ through a database provider. It is not itself a database.

An entity is a mapped class. DbSet<TEntity> is its query/change entry point. DbContext coordinates queries, change tracking, and persistence as a unit of work.

```csharp
public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Project> Projects => Set<Project>();
}
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
```

A web context is normally scoped to one request. It is not thread-safe; never share it among concurrent operations or register it as a singleton. Keep secrets in deployment configuration.

LINQ composition is usually deferred. ToListAsync/AnyAsync executes a query. Add/Remove/property changes affect context state; SaveChangesAsync persists them. A relational SaveChanges is normally transactional.

**Mistakes:** forgetting SaveChanges; assuming a query executes when written; assuming providers translate all expressions identically.
**Exercise:** query one project and add one row; identify read and commit lines.
**Interview:** DbContext coordinates a unit of work, queries, tracking, and persistence. Is it thread-safe? No.
**Recall:** [ ] Explain ORM/provider/entity/context/set. [ ] Mark query and save boundaries.