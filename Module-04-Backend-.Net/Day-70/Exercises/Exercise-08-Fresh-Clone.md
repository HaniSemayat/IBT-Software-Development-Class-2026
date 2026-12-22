# Day 70 — Exercise 8: Fresh Clone Verification

## Objective

Verify that the repository can be cloned into a clean directory, configured using the README and tested without relying on the original working environment.

## Procedure

1. Commit and push the Day 70 work.
2. Clone the repository into a separate temporary folder.
3. Follow the root README instructions.
4. Install or restore required dependencies.
5. Configure required secrets locally without committing them.
6. Build and start the API.
7. Run the Newman regression suite.
8. Record all failures and their causes.

## Existing known requirements

- .NET 8 SDK.
- Node.js and npm.
- Newman.
- Required JWT signing key supplied through secure local configuration.
- API base URL used by the existing collection: `http://localhost:5059`.

## Results

| Check | Result |
|---|---|
| Fresh clone | Pending |
| README setup instructions | Pending |
| Dependency restore | Pending |
| API build | Pending |
| API startup | Pending |
| Newman regression suite | Pending |
| HTML report generation | Pending |

## Important

Do not copy `node_modules`, `bin`, `obj`, local secrets or other generated folders from the original project.

Use the README as the source of truth for setup instructions.

## Conclusion

Complete after a fresh clone has successfully followed the documented setup and test procedure.
