# SQL and Performance

EF Core translates LINQ through a provider; database plans, indexes, parameters, and data distribution drive performance. Inspect SQL with development logging or ToQueryString when supported. Avoid sensitive parameter logging in production.

Indexes improve selected filters/joins/orderings but cost storage and writes. Composite key order matters; add indexes for measured query patterns and enforce uniqueness in the DB.

Raw SQL suits provider features or measured queries awkward in LINQ. Use parameterized APIs; never concatenate untrusted input. Set-based updates/deletes avoid loading rows but bypass tracking and per-entity logic.

Measure realistic workloads. Capture SQL/timing, inspect database plans, look for round trips, scans, huge joins, excess columns, missing indexes, then compare one targeted change.

**Exercise:** inspect SQL/plan for a paged query and identify a measured improvement.
**Interview:** raw SQL is appropriate for provider capability or measured needs with safe parameterization.
**Recall:** [ ] Index benefit/cost. [ ] Explain investigation steps.