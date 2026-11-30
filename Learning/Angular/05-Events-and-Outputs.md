# Events and Outputs

DOM bindings handle browser events; component outputs communicate intent upward. Modern output() and EventEmitter are both encountered. Use typed payloads and keep business logic in the owning use-case layer.

## Example

```ts
selected = output<number>(); open(id:number) { this.selected.emit(id); }
```

## Exercise and interview practice

Emit an ID and let the parent navigate. Explain inputs down and outputs up.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
