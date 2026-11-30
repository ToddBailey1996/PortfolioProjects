# Events and Forms

Blazor event handlers connect DOM events to C# methods:
```razor
<button @onclick="SaveAsync" disabled="@isSaving">Save</button>
<input @bind="searchText" />
@code {
 private string searchText = "";
 private bool isSaving;
 private async Task SaveAsync() { isSaving = true; try { /* save */ } finally { isSaving = false; } }
}
```
Handlers may be synchronous or return Task. Prefer async handlers for I/O; don't use async void. Blazor schedules rendering after normal event callbacks, so manual StateHasChanged is often unnecessary.

`@bind` connects a value and change event. Bind to the correct value type and use explicit callbacks when validation or side effects need control. Avoid starting unobserved tasks from an event handler.

Use disabled/loading states to prevent accidental duplicate submissions, but enforce correctness on the server too. UI state is not a security or concurrency boundary.

**Exercise:** add a search field and async save button with loading/error feedback.
**Interview:** why Task over async void? Task communicates completion/errors and can be awaited.
**Recall:** [ ] Explain event callback rendering. [ ] Explain why client state cannot enforce server rules.