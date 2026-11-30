# Dependency Injection

DI supplies services. Root providers commonly share one application instance; component providers scope instances to a subtree. inject() and constructor injection are both used. Avoid unintended duplicate or user-specific singleton state.

## Example

```ts
@Injectable({providedIn:'root'}) export class ProjectService {}
```

## Exercise and interview practice

Inject a service and replace it with a fake in a test. Explain provider scope.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
