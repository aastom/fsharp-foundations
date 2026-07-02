// Step 2: Value Bindings and Basic Types
// In F#, you bind values to names using the `let` keyword.

// It'''s common for beginners to think of these as "immutable variables".
// While that'''s a helpful starting point, the more precise term is "value binding".
// The name is bound to the value. The value itself doesn'''t change.
let myNumber = 42
let myName = "John"
let isLearning = true

// You can explicitly declare the type, but F# type inference is very powerful.
let myFloat: float = 3.14

printfn "Number: %d" myNumber
printfn "Name: %s" myName
printfn "Is Learning? %b" isLearning
printfn "Float: %f" myFloat

// What happens if you try to change a value?
// The following line will cause a compile-time error because values are immutable by default.
// myNumber <- 43 // Uncomment this line to see the error.
