# State and Rendering

A component re-renders when its state changes through events, parameter updates, cascading values, or explicit notification. A normal event handler causes a render after completion. Call StateHasChanged when state changes from a callback Blazor does not observe, such as some external event sources.

Component fields hold local state. Parent parameters provide inputs; shared application state belongs in an injected state service or another deliberate store. Keep state ownership clear. In server-side interactive Blazor, scoped service lifetime can be circuit-scoped rather than request-scoped; in WebAssembly, DI lifetimes have different practical meaning. Avoid storing user-specific state in a singleton.

When asynchronous work completes, ensure the component is still relevant before updating state if it can be disposed or navigation can change. StateHasChanged requests a render; it does not make unsafe concurrency safe.

Use `@key` in repeated elements/components when identity matters:
```razor
@foreach (var item in items) { <ProjectRow @key="item.Id" Project="item" /> }
```

**Mistakes:** duplicated sources of truth; singleton user state; unnecessary forced renders; missing list keys.
**Exercise:** add/remove/reorder rows and verify each row keeps its intended state.
**Interview:** StateHasChanged requests a render; it is not needed after every normal event.
**Recall:** [ ] Identify state owner. [ ] Explain when keys and manual render notification help.