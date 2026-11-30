# Forms and Validation

Blazor's EditForm coordinates an edit model and validation. Data annotations are supported through a validator component:
```razor
<EditForm Model="model" OnValidSubmit="SaveAsync">
 <DataAnnotationsValidator />
 <ValidationSummary />
 <label>Name <InputText @bind-Value="model.Name" /></label>
 <ValidationMessage For="@(() => model.Name)" />
 <button type="submit">Save</button>
</EditForm>
```
Use a dedicated input model/DTO instead of binding a persistence entity directly. Validation messages help the user but do not replace server-side validation, authorization, or database constraints.

OnValidSubmit runs only when client-side validation passes. OnSubmit gives explicit control over validation. Show server validation failures near relevant fields where possible, and preserve entered data after recoverable errors.

For custom rules, implement validation appropriate to the framework/version or validate in application services and map errors into the UI. Avoid assuming client validation prevents crafted HTTP requests.

**Exercise:** add required/max-length validation and display a server-side error.
**Interview:** client-side validation improves feedback; why validate again on server? Requests can bypass the UI.
**Recall:** [ ] Explain EditForm/model/validator. [ ] Separate UX validation from authoritative rules.