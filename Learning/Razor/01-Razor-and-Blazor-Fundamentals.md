# Razor and Blazor Fundamentals

Razor is a syntax that combines HTML markup with C# expressions and code. A `.razor` file defines a Razor component in Blazor: a reusable UI unit that can render markup, accept parameters, handle events, and use injected services.

Razor is also used in MVC views (`.cshtml`) and Razor Pages. Those server-render HTML as part of request/response handling; Blazor components can maintain interactive UI state and update rendered output. Blazor can run interactions on the server or in the browser using WebAssembly. Modern ASP.NET Core also supports render modes that combine static server rendering with interactive components.

A simple component:
```razor
<h1>Hello, @Name</h1>

@code {
    [Parameter] public string Name { get; set; } = "there";
}
```

Components are composed into a tree. Parent components pass data to children; children notify parents through callbacks. The renderer updates DOM output when component state changes.

Hosting model and render mode affect where code runs, service availability, connection behavior, and interop. Do not assume a component is interactive just because it uses .razor; inspect the app's routes, render mode, and startup configuration.

**Exercise:** find one component in PortfolioAdmin, trace its parent/layout, and identify whether it is interactive.
**Interview:** Razor is the templating syntax; Blazor is the component framework using Razor to build interactive UI.
**Recall:** [ ] Compare Razor Pages, MVC views, and Blazor components. [ ] Explain hosting/render mode.