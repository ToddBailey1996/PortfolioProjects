# Testing Razor Components

Component tests render components with controlled parameters and services, then assert visible output and interactions. bUnit is a common community testing library; confirm compatibility with the app's .NET version. Use unit tests for isolated component behavior and end-to-end tests for real navigation, browser behavior, and identity integration.

Register fake services in the test context rather than making real API calls. Test loading, empty, success, error, validation, and event callback behavior. Keep assertions about user-visible behavior instead of private fields.

Integration tests should separately cover API/data rules and authorization. A component rendering test does not prove the API is secure or EF queries work.

**Exercise:** test a list component with fake service responses for empty and populated states; trigger a button and assert callback behavior.
**Interview:** what does a component test prove? Rendering/interactions under controlled inputs; not full browser/provider behavior.
**Recall:** [ ] Distinguish component, integration, end-to-end tests. [ ] Test error and empty states.