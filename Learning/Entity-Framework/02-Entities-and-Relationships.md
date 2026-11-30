# Entities and Relationships

A primary key identifies a row. A foreign key stores the related key; a navigation property provides object-oriented access and does not automatically load the related row.

```csharp
public class Project {
 public int Id { get; set; }
 public required string Name { get; set; }
 public int OwnerId { get; set; }
 public AppUser Owner { get; set; } = null!;
}
public class AppUser {
 public int Id { get; set; }
 public ICollection<Project> Projects { get; } = new List<Project>();
}
```

This is one-to-many: Project is dependent and carries OwnerId. One-to-one has a dependent FK. Many-to-many can use an implicit join table; use an explicit join entity when the association has fields or behavior.

Conventions infer common mappings. Attributes suit simple rules; Fluent API handles complex or explicit mapping:
```csharp
modelBuilder.Entity<Project>().HasOne(p => p.Owner)
 .WithMany(u => u.Projects).HasForeignKey(p => p.OwnerId)
 .OnDelete(DeleteBehavior.Restrict);
```
Choose delete behavior deliberately and enforce invariants with database constraints.

**Exercise:** model owner/project and decide what deleting an owner means.
**Interview:** FK is scalar stored relationship data; navigation is an object reference/collection. Explicit join entities model meaningful association data.
**Recall:** [ ] Identify principal, dependent, FK. [ ] Explain 1:1, 1:many, many:many.