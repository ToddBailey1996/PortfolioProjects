# Authentication and Authorization

Authentication identifies a user; authorization decides what that user may do. Blazor can use authentication state to show different UI, but hiding a button or route is not sufficient protection. APIs and server operations must enforce access.

Use framework authorization components/policies where appropriate, and protect server endpoints with authorization attributes or policy checks. For interactive server components, consider how authentication state is established and refreshed. For WebAssembly, tokens and client code are exposed to the browser; keep secrets on the server and follow the application's identity-provider guidance.

Avoid storing sensitive data in client-side state or browser storage without understanding the threat model. Validate ownership and permissions for each resource, not only whether a user is signed in.

**Mistakes:** treating hidden UI as enforcement; checking role only on list page but not detail/API; leaking sensitive details in error states.
**Exercise:** restrict an edit action by policy and verify the API independently rejects unauthorized calls.
**Interview:** authentication vs authorization? Identity vs permission decision.
**Recall:** [ ] Identify enforcement boundary. [ ] Explain per-resource access checks.