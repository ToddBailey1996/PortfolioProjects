# Performance and Accessibility

Keep components focused and avoid repeated expensive computation during rendering. Cache derived data when it is genuinely expensive and invalidation is clear. Use pagination/virtualization for large lists, but understand that virtualization needs a data strategy and accessible behavior.

Avoid unnecessary cascading updates and large rerendering subtrees. Use stable @key values for changing lists. Measure before optimizing; network latency and API query design may dominate rendering time.

Accessibility is part of correctness: use semantic HTML, labels for inputs, keyboard-operable controls, visible focus, meaningful headings, and accessible error/status announcements. Use aria attributes only when native semantics are insufficient. Test keyboard navigation and screen reader flow.

Interactive server mode has connection and latency trade-offs; WebAssembly has download/startup costs. Choose and measure based on user needs and deployment constraints.

**Exercise:** make a paged project list keyboard-friendly and verify labels/errors.
**Interview:** name two performance and two accessibility checks.
**Recall:** [ ] Measure before optimizing. [ ] Use semantic controls and labels.