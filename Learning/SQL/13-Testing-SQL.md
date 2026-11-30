# Testing SQL

Integration tests against a disposable database verify actual SQL, constraints, and transactions. Mocks do not prove provider behavior. Match engine to behavior under test and seed deterministic data.

## Example

```sql
Create isolated rows, invoke the data-access operation, assert results, then clean up.
```

## Exercise and interview practice

Test empty rows, NULLs, duplicate keys, FK violation, rollback, and paging ties. Explain what mocks miss.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
