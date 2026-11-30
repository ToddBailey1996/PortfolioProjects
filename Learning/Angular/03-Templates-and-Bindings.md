# Templates and Bindings

Interpolation renders text; property binding sets a property; event binding handles actions. Use supported @if/@for or the project's existing syntax. Track repeated items by stable identity; avoid logic/side effects in templates.

## Example

```html
<h1>{{ title }}</h1><button [disabled]='loading' (click)='refresh()'>Refresh</button>
```

## Exercise and interview practice

Render loading/empty/populated states. Explain property vs attribute binding and stable list tracking.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
