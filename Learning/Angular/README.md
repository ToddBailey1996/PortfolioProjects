# Angular Learning Guide

A staged guide to Angular and TypeScript: components, templates, DI, HTTP, routing, forms, state, security, tests, and performance. Follow the version and style already used by the app; Angular APIs evolve.

## Roadmap

| File | Focus |
|---|---|
| [Angular Fundamentals](01-Angular-Fundamentals.md) | Angular is a TypeScript framework composed of components, templates, services, routing, and forms |
| [TypeScript for Angular](02-TypeScript-for-Angular.md) | TypeScript gives compile-time types; they erase at runtime and do not validate JSON |
| [Templates and Bindings](03-Templates-and-Bindings.md) | Interpolation renders text; property binding sets a property; event binding handles actions |
| [Components and Inputs](04-Components-and-Inputs.md) | Components define focused UI contracts |
| [Events and Outputs](05-Events-and-Outputs.md) | DOM bindings handle browser events; component outputs communicate intent upward |
| [Dependency Injection](06-Dependency-Injection.md) | DI supplies services |
| [Services and HTTP](07-Services-and-HTTP.md) | Services encapsulate API calls |
| [Routing and Navigation](08-Routing-and-Navigation.md) | Routes map URLs to components |
| [Forms and Validation](09-Forms-and-Validation.md) | Reactive forms model controls/validators in TypeScript; template-driven forms center setup in markup |
| [State and RxJS](10-State-and-RxJS.md) | Keep a clear source of truth: component state, shared service, or state library |
| [Lifecycle and Async Work](11-Lifecycle-and-Async.md) | Common hooks include ngOnInit, ngOnChanges, ngAfterViewInit, and ngOnDestroy |
| [Authentication and Guards](12-Authentication-and-Guards.md) | Authentication identifies a user; authorization decides permissions |
| [Testing Angular](13-Testing-Angular.md) | Component tests verify visible behavior with controlled inputs; service tests can inspect HttpClient requests with app tooling |
| [Performance and Accessibility](14-Performance-and-Accessibility.md) | Use lazy routes, stable tracking, pagination for large data, and profile before optimizing |
| [Angular Interview Questions](15-Interview-Questions.md) | Practice examples and trade-offs: component, DI, input/output, bindings, signal vs Observable, forms, lazy route, guard, switchMap, HttpClient, tests, accessibility |

## How to use this guide

Start with 01–05, then 06–11, then 12–14. Finish with interview practice in 15.
