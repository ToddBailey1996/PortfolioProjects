# SQL Fundamentals

SQL is declarative: describe a result and let the engine choose a plan. Tables contain typed columns and rows. NULL is unknown/absent and uses three-valued logic; test it with IS NULL.

## Example

```sql
SELECT Id, Name FROM Projects WHERE IsPublished = 1 ORDER BY Name, Id;
```

## Exercise and interview practice

Create a scratch table and query published rows. Explain NULL and why ORDER BY is needed.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
