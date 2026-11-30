# Lifecycle and Async Work

Common component lifecycle methods include:
- OnInitialized / OnInitializedAsync: one-time initialization for component instance.
- OnParametersSet / OnParametersSetAsync: respond to incoming parameter changes.
- OnAfterRender / OnAfterRenderAsync: work after UI render, especially DOM interop.
- Dispose / DisposeAsync: release subscriptions/resources.

Do not put code after an await in OnAfterRenderAsync that causes an unconditional StateHasChanged, or you can create an infinite render cycle. Use the firstRender flag for one-time JS initialization.

Async loading should expose loading/error states and avoid blocking synchronously. Parameters may change while a request is in flight; use cancellation or sequence checks so stale results do not overwrite newer state. Cancel/dispose work when appropriate.

Static prerendering may run initialization before the interactive component starts, so initialization can happen more than once depending on render mode and state persistence. Avoid duplicate writes and account for prerender behavior.

**Exercise:** load data when a route parameter changes and prevent an older request replacing newer results.
**Interview:** what is OnAfterRenderAsync for? Post-render work such as JS interop.
**Recall:** [ ] Match lifecycle to task. [ ] Explain async race and prerender caveats.