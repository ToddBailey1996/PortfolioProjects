# Routing and Navigation

Routes map URLs to components. Route params identify resources; query params often hold filters/page. Lazy routes defer feature code. Guards improve UX but do not secure APIs. Avoid sensitive URL data.

## Example

```ts
{path:'projects/:id', loadComponent:()=>import('./detail').then(m=>m.Detail)}
```

## Exercise and interview practice

Add a detail route and link. Explain route vs query params and guard vs server authorization.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
