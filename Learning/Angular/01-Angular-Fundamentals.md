# Angular Fundamentals

Angular is a TypeScript framework composed of components, templates, services, routing, and forms. Modern Angular favors standalone components; older apps may use NgModules. Browser bundles are inspectable, so never embed secrets.

## Example

```ts
@Component({selector:'app-projects', standalone:true, template:'<h1>Projects</h1>'}) export class ProjectsComponent {}
```

## Exercise and interview practice

Trace bootstrap to root component to routed page. Explain component, template, service, and client trust boundary.

## Recall checklist

- [ ] Explain the main idea in your own words.
- [ ] Identify a common mistake and a practical trade-off.
- [ ] Check provider/framework version behavior where relevant.
