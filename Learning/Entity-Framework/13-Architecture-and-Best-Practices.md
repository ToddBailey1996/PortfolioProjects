# Architecture and Best Practices

Endpoints handle HTTP, authorization, and response codes; application logic coordinates use cases; EF Core persists. Use services/handlers when they clarify behavior, not to add layers automatically. DbContext already gives unit-of-work and set access; repositories help when they add a real boundary or domain operation.

Register context scoped to a request/unit of work. It is not thread-safe. For background work create a scope or use a context factory; do not retain request context in a singleton.

Use DTOs, validate and authorize, and enforce integrity in the database. Pass cancellation tokens. Translate known persistence failures without leaking internals/secrets. Review migrations, inspect important SQL, avoid hidden lazy loading, handle uniqueness/concurrency deliberately.

**Exercise:** trace an endpoint from DTO through query/save to response; identify scope, constraints, cancellation, errors.
**Interview:** repository is optional; add it when it earns complexity. Save at the deliberate unit-of-work boundary.
**Recall:** [ ] Explain scope/thread safety. [ ] Describe separation of API contracts and persistence.