# Transactions and Concurrency

Transactions group work atomically; isolation controls what concurrent work sees. Locks, MVCC, deadlocks, and syntax depend on engine. Keep transactions short and only retry safe/idempotent work.

## Example

```sql
BEGIN TRANSACTION; UPDATE Accounts SET Balance=Balance-@Amount WHERE Id=@From; UPDATE Accounts SET Balance=Balance+@Amount WHERE Id=@To; COMMIT;
```

## Exercise and interview practice

Transfer between scratch accounts; force an error and verify rollback. Explain atomicity and isolation.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
