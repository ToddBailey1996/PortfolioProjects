# Joins and Relationships

INNER JOIN keeps matching pairs; LEFT JOIN preserves every left row. One-to-many joins repeat parent values. Right-side filters in WHERE can remove unmatched LEFT rows; aggregate joins can multiply counts.

## Example

```sql
SELECT p.Id, p.Name, u.DisplayName FROM Projects p INNER JOIN Users u ON u.Id=p.OwnerId;
```

## Exercise and interview practice

List every user including those with zero projects. Explain join cardinality.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
