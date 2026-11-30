# Routing and Layouts

Blazor routing maps URL paths to components, usually marked with `@page`:
```razor
@page "/projects/{Id:int}"
<h1>Project @Id</h1>
@code { [Parameter] public int Id { get; set; } }
```
Route parameters become component parameters. Use constraints where suitable and handle invalid/missing data deliberately. Query strings can be read with supported navigation APIs or binding patterns appropriate to the target framework version.

A Router component discovers routable components and can display NotFound content. Layouts provide shared shell markup; a page selects one using `@layout` or project conventions. NavigationManager navigates in code, while NavLink provides route-aware links.

Use authorization-aware routing/UI as a user experience choice, but always enforce authorization at the server/API boundary. Keep route names and URL structure predictable.

**Exercise:** add a detail route with an integer ID and a link from the list.
**Interview:** what is a layout? Shared outer UI composed around routed page content.
**Recall:** [ ] Explain @page and route parameters. [ ] Distinguish UI hiding from access control.