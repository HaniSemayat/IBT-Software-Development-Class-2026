# Exercise 01 – Email Contracts

## Goal
Separate an email message from the mechanism that sends it.

## Implementation
- `EmailMessage` contains To, Subject, HtmlBody, and TextBody.
- `IEmailSender.SendAsync` returns `Result<string>`.
- `FileEmailSender` writes development messages to a local `.eml` outbox.

## Safety
Only `example.com` recipients are accepted. No external email provider is configured.
