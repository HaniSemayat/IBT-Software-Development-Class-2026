# Day 70 — Exercise 6: Dependency Failure Drill

## Objective

Test how the API behaves when non-critical external dependencies fail.

The API should continue accepting orders when optional notification or AI services are unavailable.

## Existing architecture

- Email: local file-based development adapter.
- SMS: local file-based development adapter.
- AI: fake client by default; hosted client available through configuration.
- File storage: local file storage.
- Notification and complaint queues: in-memory.

## Failure scenarios

| Dependency | Experiment | Expected behavior | Actual result |
|---|---|---|---|
| Email | Configure an unreachable mail endpoint if a real mail adapter is available | Order creation remains available; notification failure is recorded | Pending |
| AI | Disable AI or simulate provider failure | Complaint is accepted and falls back to general support | Pending |
| File storage | Make storage unavailable or simulate a write failure | Upload fails with a controlled error; ordering remains available | Pending |

## Verification rules

- Do not claim an SMTP failure test when the application uses only FileEmailSender.
- Do not claim a hosted AI outage test when the fake client is selected.
- Do not damage existing user files to simulate storage failure.
- Record the actual HTTP status, error code, logs and order behavior.

## Results

**Status: Pending runtime experiments.**

## Conclusion

Complete after each dependency has been tested using a meaningful failure simulation and the observed behavior has been recorded.
