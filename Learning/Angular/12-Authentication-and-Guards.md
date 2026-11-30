# Authentication and Guards

Authentication identifies a user; authorization decides permissions. UI/guards guide navigation, but APIs must enforce access and resource ownership. Client bundles expose code and configuration; never embed client secrets or log tokens.

## Example

```ts
Use a guard for UX, then authorize every protected operation on the API.
```

## Exercise and interview practice

Test the guard and independently verify unauthorized API access is rejected. Explain identity vs permissions.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
