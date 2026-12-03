# Exercise 05 – Stream Position and Rewinding

## Goal
Understand why reading a file header changes the stream position.

## Explanation
When validation reads the first bytes to inspect the image signature, the stream position advances. If the same stream is then passed to storage without rewinding, storage may receive only the remaining bytes or an empty file.

## Correct approach
After inspecting a seekable stream, reset its position to zero before copying it.

The implementation uses a separate newly opened file stream for storage after validation. A newly opened stream begins at position zero.

## Verification
Compare a deliberately broken implementation that stores from an already-consumed stream with the corrected implementation. Do not leave the broken version in the project.
