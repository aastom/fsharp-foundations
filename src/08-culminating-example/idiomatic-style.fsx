// Step 8: Culminating Example (Idiomatic Style)
//
// GOAL: Given a list of numbers, create a list of strings,
// labelling each number as "even" or "odd".
//
// This version refactors the "Foundation Style" example to use the
// more powerful, functional, and idiomatic F# patterns we'''ve learned,
// including `List.map` and the pipeline operator `|>`.

let numbers = [ 1; 2; 3; 4; 5; 6; 7; 8 ]

// A function that encapsulates the logic for a single number.
let labelNumber num =
    if num % 2 = 0 then
        sprintf "%d is even" num
    else
        sprintf "%d is odd" num

// The entire operation becomes a simple, declarative data pipeline.
let finalResult =
    numbers
    |> List.map labelNumber // Transform the list of numbers into a list of strings.

printfn "Idiomatic Style Result: %A" finalResult

// WHY THIS IS BETTER:
// 1. **Immutability:** No mutable variables are needed. The code is safer and easier to reason about.
// 2. **Readability:** The code reads as a series of transformations. "Take the numbers, then map them to labels."
// 3. **Conciseness:** It expresses the *what* (the transformation) not the *how* (the loop).
// 4. **Composability:** The `labelNumber` function is a small, reusable, testable unit.
