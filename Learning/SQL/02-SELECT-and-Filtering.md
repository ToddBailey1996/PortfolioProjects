# SELECT and Filtering

Select only needed columns. WHERE filters rows; ORDER BY gives deterministic order. Use parameters for user values. NULL requires IS NULL, not = NULL. Pagination needs stable ordering.

## Example

```sql
SELECT Id, Name FROM Projects WHERE OwnerId = @OwnerId ORDER BY Name, Id;
```

## Exercise and interview practice

Filter by date/status and add a unique sort tie-breaker. Explain WHERE vs HAVING.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
