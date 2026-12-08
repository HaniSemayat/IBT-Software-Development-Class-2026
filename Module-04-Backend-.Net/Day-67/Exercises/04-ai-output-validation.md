# Exercise 04 - AI Output Validation

## Objective
Convert untrusted model text into a validated domain result.

## Validation steps
1. Extract JSON from possible surrounding prose or a code fence.
2. Parse the JSON; return AI_UNPARSEABLE when parsing fails.
3. Convert unknown category values to Other.
4. Clamp confidence to the range 0 through 1 and reject non-finite values safely.

## Examples
- A JSON code fence is stripped before parsing.
- A prose preamble is ignored when a valid JSON object can be extracted.
- An invented category becomes Other.
- A confidence value of 1.5 is constrained to 1.
- Unparseable output is treated as a failure and the complaint workflow can fall back.

## Security principle
Never trust model output merely because it is valid JSON.
