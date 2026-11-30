# Components and Inputs

Components define focused UI contracts. Inputs flow parent-to-child. Modern signal inputs and decorator-based @Input both exist; check app version. Treat input data as parent-owned; use content projection for supplied markup.

## Example

```ts
project = input.required<ProjectDto>();
```

## Exercise and interview practice

Build a project card with a required DTO and projected action. Explain why a child should not mutate parent-owned data.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
