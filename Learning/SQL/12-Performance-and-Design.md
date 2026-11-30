# Performance and Design

Model relationships carefully. Select needed columns, filter, paginate with stable ordering, avoid N+1 round trips, and measure actual plans, rows, and timings. Keyset pagination suits sequential large result sets; offset suits page numbers.

## Example

```sql
SELECT Id, Name FROM Projects WHERE IsPublished=1 ORDER BY Id OFFSET @Offset ROWS FETCH NEXT @Size ROWS ONLY;
```

## Exercise and interview practice

Profile a list query, reduce columns, and compare a measured plan. Name read/write and cache invalidation trade-offs.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
