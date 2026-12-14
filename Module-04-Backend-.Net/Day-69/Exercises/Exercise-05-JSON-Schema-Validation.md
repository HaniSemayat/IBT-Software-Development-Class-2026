# Exercise 5 – JSON Schema Validation

## Objective

Validate API response structures to ensure that endpoints return the expected JSON properties and data types.

## Restaurant Response Validation

The restaurant listing request includes checks for the expected restaurant response structure.

Schema validation helps detect unexpected changes to API responses, such as missing properties, incorrect data types, or additional fields that are not part of the expected contract.

## Menu Response Validation

The menu listing endpoint is available at:

`GET /api/v1/restaurants/{id}/menu`

The current collection checks that the endpoint responds successfully. A complete strict JSON Schema assertion for this response is still pending.

## Strict Schema Requirements

The planned schema validation should:

- Define the expected response properties.
- Specify the expected data types.
- Mark required properties.
- Use `additionalProperties: false` where the API contract does not allow extra fields.
- Validate both restaurant and menu listing responses.

## Current Status

| Validation | Status |
|---|---|
| Restaurant response structure checks | Implemented |
| Menu endpoint successful response check | Implemented |
| Strict restaurant JSON Schema | Needs verification |
| Strict menu JSON Schema | Pending |
| `additionalProperties: false` on both schemas | Pending verification |

## Result

The exercise establishes the importance of validating API response contracts. The existing tests provide basic structural and status-code coverage, while complete strict schema validation remains a follow-up task.