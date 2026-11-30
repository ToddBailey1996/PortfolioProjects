# Razor Syntax and Expressions

Razor starts in markup and switches to C# with `@`. A simple expression is rendered into output:
```razor
<p>Welcome, @userName!</p>
<p>Total: @(quantity * unitPrice)</p>
```
Use `@(...)` when an expression needs grouping or parsing clarity.

Code blocks use `@{ ... }` for local calculations and `@code { ... }` for component members:
```razor
@code {
    private int count;
    private void Increment() => count++;
}
<button @onclick="Increment">Count: @count</button>
```
Prefer clear component methods and derived properties over large inline code blocks.

Control flow uses familiar C#:
```razor
@if (isLoading) { <p>Loading…</p> }
else { <p>Ready</p> }
```
Use `@foreach` for repeated markup and provide `@key` for stable identity when list items can change.

Razor parsing can be ambiguous around markup, generics, and attributes. Use parentheses or explicit code blocks when needed. HTML-encode ordinary values; avoid rendering untrusted content as raw markup.

**Mistakes:** putting too much logic in markup; using `MarkupString` with untrusted input; forgetting stable keys in changing lists.
**Exercise:** render loading, empty, and populated states for a list.
**Interview:** what does @ do? It transitions Razor markup into a C# expression or block.
**Recall:** [ ] Expression vs code block. [ ] Explain safe output and @key.