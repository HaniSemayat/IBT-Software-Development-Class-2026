# Exercise 07 - Blocking Calls

The initial source scan found no actual `.Result` property access or `.Wait()` calls.

Some matches were false positives because the API uses a method named `Result(...)` to construct HTTP error responses. PowerShell search is case-insensitive.

The API should continue using async/await for asynchronous operations and avoid blocking task operations.
