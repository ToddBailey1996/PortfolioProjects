# Transactions and Concurrency

A transaction commits or rolls back a group of operations. A relational SaveChanges is normally transactional. Use explicit transactions across multiple saves/commands that must be atomic, and keep them short.

```csharp
await using var tx = await db.Database.BeginTransactionAsync(token);
try { await db.SaveChangesAsync(token); await tx.CommitAsync(token); }
catch { await tx.RollbackAsync(token); throw; }
```
A database transaction cannot roll back email or HTTP calls; use an outbox/coordination approach when required.

Optimistic concurrency uses a token (such as SQL Server rowversion). If another writer changed the row, save raises DbUpdateConcurrencyException. Provider support varies. Reload, merge, retry, or report conflict based on business rules. Isolation semantics are provider-specific; retries should be idempotent.

**Exercise:** two contexts edit the same row with a token; decide API behavior.
**Interview:** optimistic concurrency detects changed data at save time.
**Recall:** [ ] Transaction/save boundary. [ ] Database vs external side effects.