# Razor and Blazor Interview Questions

Answer simply, then give an example and trade-off.

## Fundamentals
**What is Razor?** Syntax combining HTML markup with C# expressions and blocks.
**What is a Blazor component?** A reusable UI unit that renders markup, accepts parameters, handles events, and can use services.
**Razor Pages vs Blazor?** Razor Pages are request/response server-rendered pages; Blazor components support interactive component state. MVC views are templates rendered by MVC actions.

## Components and state
**How pass data to child?** Parameters flow from parent to child.
**How notify parent?** EventCallback, often typed.
**What causes render?** Observed events, parameter/cascading updates, or StateHasChanged when needed.
**Why @key?** Preserve identity of repeated elements as lists change.

## Async and lifecycle
**Which lifecycle for loading?** Usually OnInitializedAsync or OnParametersSetAsync depending on inputs.
**When JS interop?** Usually OnAfterRenderAsync after DOM exists.
**Why avoid async void?** Errors/completion cannot be reliably awaited.
**How prevent stale response?** Cancellation or sequence/version check.

## Security and forms
**Does hiding a button authorize?** No; enforce permission at server/API boundary.
**Why validate on server too?** Browser requests can be crafted or bypass the UI.
**What does EditForm do?** Coordinates edit model, inputs, validation, and submit handling.

## Design and performance
**Why inject service?** Separation, reusable data access, and testability.
**How avoid N+1?** Shape API query deliberately and inspect database calls; component rendering alone cannot fix backend query design.
**What test styles?** Component, integration, and end-to-end each cover different boundaries.

## Practical challenge
Design a project admin list. Explain loading/error/empty/success states, typed service, DTOs, route/navigation, authorization enforcement, form validation, and tests.

## Recall
- [ ] Explain Razor vs Blazor vs Razor Pages.
- [ ] Trace data, event, and render flow.
- [ ] Identify server security boundary and hosting trade-offs.