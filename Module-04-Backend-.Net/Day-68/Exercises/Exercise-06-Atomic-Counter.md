# Exercise 06 - Thread-Safe Singleton Counter

A singleton counter can be accessed by many concurrent requests.

A plain `_count++` operation is not atomic. Concurrent increments can overwrite one another, resulting in a count lower than the number of requests.

The final implementation uses `Interlocked.Increment`, which performs the increment atomically.

The development endpoint exposes the counter for a simple concurrency demonstration.
