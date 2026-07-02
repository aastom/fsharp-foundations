// Step 7: The "Aha!" Moment - The Pipeline Operator
// The pipeline operator `|>` is a cornerstone of readable F# code.
// It takes the value on its left and passes it as the *last* argument
// to the function on its right.

let numbers = [ 1; 2; 3; 4; 5 ]

// Let'''s re-write our `List.map` example from the previous step.
//
// Without the pipeline:
// let squaredNumbers = List.map (fun n -> n * n) numbers

// With the pipeline:
let squaredNumbers =
    numbers
    |> List.map (fun n -> n * n) // Take `numbers` and "pipe" them into `List.map`

printfn "Original: %A" numbers
printfn "Pipelined and Squared: %A" squaredNumbers

// The real power comes from chaining operations. It creates a readable,
// top-to-bottom data flow.

let processedNumbers =
    numbers
    |> List.map (fun n -> n * 2)      // First, double each number
    |> List.filter (fun n -> n > 5)   // Then, keep only numbers greater than 5
    |> List.map (fun n -> sprintf "Value: %d" n) // Finally, format them as strings

printfn "\nChained operations result: %A" processedNumbers
