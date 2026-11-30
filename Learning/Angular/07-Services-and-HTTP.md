# Services and HTTP

Services encapsulate API calls. HttpClient returns Observables; requests generally happen on subscription. Consume via async pipe or managed subscription. Handle errors deliberately. Generic response types do not validate JSON at runtime.

## Example

```ts
list() { return this.http.get<ProjectDto[]>('/api/projects'); }
```

## Exercise and interview practice

Render loading/error/empty/success. Explain duplicate subscriptions and why secrets cannot live in client config.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
