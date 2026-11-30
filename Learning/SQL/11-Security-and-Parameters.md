# Security and Parameters

Bind untrusted values as parameters. Dynamic identifiers need a strict allowlist. Use least privilege, secret storage, and authorization filters; parameterization alone does not prevent data leaks.

## Example

```sql
SELECT Id FROM Projects WHERE OwnerId=@OwnerId;
```

## Exercise and interview practice

Parameterize a search and scope it to the current owner. Explain how values stay data rather than SQL syntax.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
