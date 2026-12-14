# Exercise 03 - Dependency Injection Scopes

BackgroundService instances are singletons.

A singleton worker must not directly depend on scoped services such as a database context. The worker uses IServiceScopeFactory to create a scope for each notification job and resolves OrderNotificationProcessor inside that scope.

A separate scope is disposed after each job.
