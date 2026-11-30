# SQL Learning Guide

A staged guide to relational SQL: queries, joins, data changes, schema, integrity, performance, and security. Dialects differ; check your database's syntax. Use a disposable database for exercises, never production.

## Roadmap

| File | Focus |
|---|---|
| [SQL Fundamentals](01-SQL-Fundamentals.md) | SQL is declarative: describe a result and let the engine choose a plan |
| [SELECT and Filtering](02-SELECT-and-Filtering.md) | Select only needed columns |
| [Joins and Relationships](03-Joins-and-Relationships.md) | INNER JOIN keeps matching pairs; LEFT JOIN preserves every left row |
| [Aggregates and Grouping](04-Aggregates-and-Grouping.md) | COUNT, SUM, AVG, MIN, MAX summarize rows |
| [Subqueries and CTEs](05-Subqueries-and-CTEs.md) | Subqueries may be scalar, correlated, or set-valued |
| [INSERT, UPDATE, DELETE](06-INSERT-UPDATE-DELETE.md) | INSERT creates, UPDATE changes, DELETE removes rows |
| [Tables and Data Types](07-Tables-and-Data-Types.md) | Choose types for meaning, range, precision, and nullability |
| [Keys and Constraints](08-Keys-and-Constraints.md) | Primary keys identify rows; foreign keys enforce references; unique constraints protect business uniqueness; CHECK and NOT NULL constrain values |
| [Indexes and Query Plans](09-Indexes-and-Query-Plans.md) | Indexes can speed selected filters, joins, and orderings at storage/write cost |
| [Transactions and Concurrency](10-Transactions-and-Concurrency.md) | Transactions group work atomically; isolation controls what concurrent work sees |
| [Security and Parameters](11-Security-and-Parameters.md) | Bind untrusted values as parameters |
| [Performance and Design](12-Performance-and-Design.md) | Model relationships carefully |
| [Testing SQL](13-Testing-SQL.md) | Integration tests against a disposable database verify actual SQL, constraints, and transactions |
| [SQL Interview Questions](14-Interview-Questions.md) | Practice concise answers with examples: WHERE/HAVING, INNER/LEFT, PK/FK, COUNT forms, NULL, indexes, transactions, injection, and plans |

## How to use this guide

Start with 01–04, then 05–09, then 10–13. Finish with interview practice in 14.
