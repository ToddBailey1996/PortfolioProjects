# Components and Parameters

A component is a reusable UI unit, usually a `.razor` file with markup and an `@code` section. Compose small focused components rather than copying repeated markup.

Parameters are inputs set by the parent:
```razor
<ProjectCard Project="project" />
```
```razor
@code {
    [Parameter, EditorRequired]
    public ProjectDto Project { get; set; } = default!;
}
```
Parameters flow downward. A child should not mutate a parameter as if it owned the parent's state. To request a change, use an EventCallback:
```razor
<button @onclick="() => OnSelected.InvokeAsync(Project.Id)">Open</button>
@code {
 [Parameter] public EventCallback<int> OnSelected { get; set; }
}
```

Use a typed callback for values, and InvokeAsync to notify the parent. Component names generally begin uppercase in markup. Use RenderFragment parameters for content slots when the parent supplies markup. Cascading parameters are useful for context shared across a subtree, but explicit parameters are easier to trace for ordinary data.

**Mistakes:** mutating inputs; oversized components; using cascading state when a direct parameter is clearer.
**Exercise:** build a reusable project card with a required DTO and selection callback.
**Interview:** parameters pass input down; EventCallback communicates an event/change up.
**Recall:** [ ] Explain one-way data flow. [ ] Know when a cascading value helps.