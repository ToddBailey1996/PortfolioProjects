# Data and API Calls

Separate UI from data access by using a service/client. A component owns display state; a service owns endpoint calls and response handling. Use typed HttpClient registration and configuration appropriate to the hosting model.

```razor
@inject IProjectApi Api
@if (loading) { <p>Loading…</p> }
else if (error is not null) { <p role="alert">@error</p> }
else { <ProjectList Projects="projects" /> }
@code {
 private IReadOnlyList<ProjectDto> projects = [];
 private bool loading = true;
 private string? error;
 protected override async Task OnInitializedAsync() { /* call Api, handle result */ }
}
```
Handle loading, empty, error, and success states. Pass cancellation where supported and avoid duplicate requests from repeated renders. Do not perform network I/O in a property getter or render expression.

Client-side validation improves usability but API/server validation remains authoritative. In WebAssembly, users can inspect downloaded code; never ship API secrets there.

**Exercise:** load projects from an API and render four states, including failure.
**Interview:** why not call API in markup? Rendering can happen repeatedly; I/O belongs in lifecycle or event code.
**Recall:** [ ] Name all UI data states. [ ] Explain client trust boundary.