// Step 3: Functions are Just Values
// In F#, functions are not special constructs; they are just another type of value you can bind to a name.

// Use `let` to define a function.
// The last expression in the function is its return value.
let add x y =
    x + y

// Call the function by providing its arguments.
let result = add 5 3

printfn "5 + 3 = %d" result

// Because functions are values, you can pass them as arguments to other functions,
// a key concept in functional programming. We'''ll see more of this in later steps.
