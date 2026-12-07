# Exercise 04 – Multiple Notification Channels

## Goal
Separate notification delivery from business events.

## Implementation
`INotificationChannel` exposes a channel name, `CanHandle`, and `SendAsync`.

The development implementation registers file-based email and SMS channels. The dispatcher receives all registered channels through `IEnumerable<INotificationChannel>` and selects compatible channels.

No real SMS gateway or email provider is used.
