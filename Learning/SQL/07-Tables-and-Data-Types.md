# Tables and Data Types

Choose types for meaning, range, precision, and nullability. Use exact decimal/numeric for money; floating point is approximate. Schema changes on populated tables need a backfill/deployment plan.

## Example

```sql
CREATE TABLE Projects (Id INTEGER PRIMARY KEY, Name VARCHAR(200) NOT NULL, Budget DECIMAL(12,2) NULL);
```

## Exercise and interview practice

Design a project table with required name, optional budget, and creation time. Explain NULL and exact numeric types.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
