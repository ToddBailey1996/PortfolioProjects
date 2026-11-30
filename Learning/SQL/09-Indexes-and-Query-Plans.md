# Indexes and Query Plans

Indexes can speed selected filters, joins, and orderings at storage/write cost. Composite column order matters. EXPLAIN/plan tools show scans, joins, estimates, and actual work. A scan is not automatically bad.

## Example

```sql
CREATE INDEX IX_Projects_Owner_Created ON Projects(OwnerId, CreatedAt);
```

## Exercise and interview practice

Compare plan and timing before/after a relevant index on realistic data. Explain composite index order.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
