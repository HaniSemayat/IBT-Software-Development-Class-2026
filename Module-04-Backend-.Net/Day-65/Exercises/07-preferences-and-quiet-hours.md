# Exercise 07 – Notification Preferences

## Goal
Model user choices for notification channels.

## Preference model
`NotificationPreference` is keyed by user and notification kind. It includes separate Email and SMS settings and a marketing opt-in flag that defaults to false.

Transactional events such as order placement, cancellation, and payment failure must not be suppressed by marketing preferences.

Quiet-hour enforcement and persistent preference storage require the next persistence/background-processing stages; the current capstone keeps the preference model separate from the delivery adapters.
