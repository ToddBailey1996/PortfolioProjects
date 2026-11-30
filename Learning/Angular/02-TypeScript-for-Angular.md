# TypeScript for Angular

TypeScript gives compile-time types; they erase at runtime and do not validate JSON. Prefer unknown to any for untrusted data, narrow values, and model finite states with discriminated unions.

## Example

```ts
type State<T> = {kind:'loading'} | {kind:'ready';data:T} | {kind:'error';message:string};
```

## Exercise and interview practice

Model loading/ready/error and validate a network payload. Explain compile-time types vs runtime checks.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
