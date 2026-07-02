// Step 5: The Imperative Bridge - `for` Loops
// F# includes familiar imperative constructs like `for` loops.
// This can be a comfortable starting point for iterating.

printfn "Printing numbers 1 to 5:"

// `for ... in ... do` iterates over a range or collection.
for i in 1 .. 5 do
    printfn "Number: %d" i

// NOTE: While `for` loops work perfectly well, they are often not the
// most *idiomatic* way to handle collections in F#. They can encourage
// a mutable, step-by-step way of thinking.

// In the next step, we will see a more functional approach to iteration.
