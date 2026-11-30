# Lifecycle and Async Work

Common hooks include ngOnInit, ngOnChanges, ngAfterViewInit, and ngOnDestroy. Use matching hook, cancel/disregard stale requests, and clean up component-owned subscriptions/timers/listeners. Preferred APIs evolve by version.

## Example

```ts
ngOnDestroy() { this.subscription.unsubscribe(); }
```

## Exercise and interview practice

Load data when route ID changes; ensure an older response cannot replace newer results.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
