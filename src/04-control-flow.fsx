// Step 4: Control Flow with if/then/else
// `if/then/else` in F# is an *expression*, not a statement.
// This means it always returns a value.

let score = 85

// The value of the `if` expression is bound to the name `grade`.
let grade =
    if score >= 90 then "A"
    else if score >= 80 then "B"
    else if score >= 70 then "C"
    else "D"

printfn "A score of %d gets you a grade of '%s'" score grade

// This expression-based nature makes code more concise and less error-prone,
// as you avoid uninitialized variables.
