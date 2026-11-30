# State and RxJS

Keep a clear source of truth: component state, shared service, or state library. Observables model streams. switchMap replaces prior inner work, useful for search where newer input supersedes older requests. Signals model synchronous reactive state.

## Example

```ts
search$.pipe(debounceTime(250), switchMap(term=>api.search(term)))
```

## Exercise and interview practice

Implement search-as-you-type with loading/error states. Explain switchMap and subscription cleanup.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
