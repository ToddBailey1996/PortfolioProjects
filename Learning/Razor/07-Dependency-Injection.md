# Dependency Injection in Razor Components

Components can inject services with `@inject` or a code-behind property:
```razor
@inject IProjectService ProjectService
```
Prefer injecting an application service rather than putting HTTP details and business rules directly in markup. Services can wrap API clients, navigation, dialogs, or domain operations.

Register services in the app's DI container. Lifetimes matter: transient creates each resolution, scoped is bounded by the relevant scope, singleton is shared for the app/process. In interactive server Blazor, scoped commonly lasts for a circuit; it is not necessarily one HTTP request. WebAssembly runs client-side, so secrets must never be placed in client code or services.

Components should not dispose services owned by DI unless they explicitly created them. A component may implement IDisposable/IAsyncDisposable to release its own subscriptions/resources.

**Mistakes:** injecting DbContext directly into a long-lived interactive component; singleton mutable user state; calling APIs from markup repeatedly.
**Exercise:** inject an interface service to load project summaries and show loading/error/empty states.
**Interview:** why inject services? Testability, separation of concerns, and centralized lifetime/configuration.
**Recall:** [ ] Explain lifetimes per hosting model. [ ] Keep secrets server-side.