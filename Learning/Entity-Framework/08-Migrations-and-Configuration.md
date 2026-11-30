# Migrations and Configuration

The model combines conventions, attributes, and Fluent API. Use Fluent API for explicit constraints, indexes, relationships, precision, table names, and complex mapping:
```csharp
modelBuilder.Entity<Project>(e => {
 e.Property(p => p.Name).HasMaxLength(200).IsRequired();
 e.HasIndex(p => p.Name);
});
```
Important invariants should also be enforced by database constraints.

A migration records schema operations from model changes: change model, create named migration, review code/snapshot, apply to test, then deploy through a controlled process. Review drops and data transformations. Migrations are not backups. Production commonly uses reviewed SQL/deployment pipeline rather than multiple app instances migrating at startup.

Keep provider/runtime/tooling versions compatible and credentials out of source control.

**Exercise:** add max length, create migration, reason about existing rows.
**Interview:** migration is a versioned schema change derived from the model.
**Recall:** [ ] Creating vs applying. [ ] Why review generated operations.