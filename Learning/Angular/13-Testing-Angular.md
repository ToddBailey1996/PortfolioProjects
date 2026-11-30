# Testing Angular

Component tests verify visible behavior with controlled inputs; service tests can inspect HttpClient requests with app tooling. Integration/e2e tests cover routing/browser behavior. Mocks do not prove API correctness or server authorization.

## Example

```ts
Configure TestBed with a fake ProjectService and assert visible output.
```

## Exercise and interview practice

Test loading, error, empty, success, validation. Explain unit vs integration vs end-to-end coverage.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
