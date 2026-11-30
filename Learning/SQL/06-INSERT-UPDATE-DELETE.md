# INSERT, UPDATE, DELETE

INSERT creates, UPDATE changes, DELETE removes rows. Specify columns, bind values, inspect WHERE clauses, and check affected row counts. Use transactions for risky maintenance.

## Example

```sql
UPDATE Projects SET Name=@Name WHERE Id=@Id;
```

## Exercise and interview practice

In a disposable DB insert/update/delete one row and verify each effect. Explain what happens if WHERE is omitted.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
