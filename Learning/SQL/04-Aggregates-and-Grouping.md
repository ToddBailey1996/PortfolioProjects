# Aggregates and Grouping

COUNT, SUM, AVG, MIN, MAX summarize rows. GROUP BY forms groups; HAVING filters groups. COUNT(column) ignores NULL while COUNT(*) counts rows. Beware join multiplication and numeric precision.

## Example

```sql
SELECT OwnerId, COUNT(*) AS Total FROM Projects GROUP BY OwnerId HAVING COUNT(*) >= 2;
```

## Exercise and interview practice

Count projects per owner. Explain WHERE vs HAVING and how joins can inflate sums.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
