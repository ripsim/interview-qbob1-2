# Question 01: which implementation is correct (about 15 minutes)

The folder `src/Interview.Serials/Merging` has four implementations of one function: [Merge1](../src/Interview.Serials/Merging/Merge1.cs), [Merge2](../src/Interview.Serials/Merging/Merge2.cs), [Merge3](../src/Interview.Serials/Merging/Merge3.cs) and [Merge4](../src/Interview.Serials/Merging/Merge4.cs). One implementation is correct. Each of the other three has one defect.

## The specification

`Merge` takes a list of serial number ranges and returns the same serial numbers as the smallest possible list of ranges.

- A range includes its `Start` and its `End`.
- For each input range, `0 <= Start <= End`. `End` can be as large as `long.MaxValue`.
- The input can be empty. The input ranges can be in any sequence, and they can overlap.
- Two ranges touch when one starts at the serial number immediately after the end of the other. `Merge` joins ranges that overlap or touch.
- The result is in ascending sequence by `Start`.
- `Merge` does not change the list that the caller gives it.

## Your task

1. Read the four implementations.
2. Write your answer in [answers/01.md](../answers/01.md).
   - **Summary:** the number of the correct implementation.
   - **Details:** one entry for each incorrect implementation. Type `defect` and press `Tab` to add an entry.
   - **Tests:** what you ran, if you ran something. Reasoning with no test run is a valid answer.
   - **Risks:** how sure you are, and what you did not examine.

You can write and run code. The reasoning in your answer has more weight than the verdict.
