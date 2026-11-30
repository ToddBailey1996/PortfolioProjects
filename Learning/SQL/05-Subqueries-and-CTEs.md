# Subqueries and CTEs

Subqueries may be scalar, correlated, or set-valued. EXISTS tests matching-row presence. A CTE names a query for readability but is not necessarily materialized. Dialect syntax and optimizer behavior vary.

## Example

```sql
SELECT p.Id FROM Projects p WHERE EXISTS (SELECT 1 FROM Tasks t WHERE t.ProjectId=p.Id AND t.IsOpen=1);
```

## Exercise and interview practice

Find owners with no open tasks using NOT EXISTS. Explain why NOT IN and NULL can surprise.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
