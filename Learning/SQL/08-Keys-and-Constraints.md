# Keys and Constraints

Primary keys identify rows; foreign keys enforce references; unique constraints protect business uniqueness; CHECK and NOT NULL constrain values. Choose cascades deliberately.

## Example

```sql
CREATE TABLE Projects (Id INT PRIMARY KEY, OwnerId INT NOT NULL, Name VARCHAR(200) NOT NULL, FOREIGN KEY (OwnerId) REFERENCES Users(Id));
```

## Exercise and interview practice

Add FK and uniqueness constraints, then try invalid inserts. Explain why DB constraints protect every writer.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
