# JavaScript Interop

Most UI should use Blazor components, but browser-only features may require JavaScript interop. Use IJSRuntime to call JS functions. For JS calling .NET, expose a narrowly scoped .NET method and manage references carefully.

Interop is asynchronous in many scenarios:
```csharp
await JS.InvokeVoidAsync("myUi.focus", elementReference);
```
Use ElementReference after rendering when the DOM element exists. Do DOM-dependent work from OnAfterRenderAsync, not during initialization. Avoid using JS to mutate DOM that Blazor owns; the two renderers can conflict.

For server-side interactive rendering, JS interop is unavailable during static prerender and requires an active browser connection. Handle that lifecycle. Dispose DotNetObjectReference and JS modules to prevent leaks. Avoid passing secrets or trusting browser-provided values.

**Exercise:** implement focus for a search input after a button click.
**Interview:** why OnAfterRender for DOM interop? The rendered element must exist.
**Recall:** [ ] Identify prerender limitation. [ ] Explain disposal and DOM ownership.