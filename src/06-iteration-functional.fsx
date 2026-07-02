// Step 6: The Functional Pivot - Collection Processing
// The idiomatic F# way to "iterate" is to transform data.
// We use functions to process collections, most commonly lists.

// An F# list is an immutable, ordered collection.
let numbers = [ 1; 2; 3; 4; 5 ]

// `List.iter` is like a `for` loop. It applies a function to each element.
printfn "Using List.iter:"
let printNumber n = printfn "Number: %d" n
List.iter printNumber numbers

// `List.map` is more powerful. It transforms each element in a list
// and returns a *new* list with the transformed elements.
printfn "\nUsing List.map to create a new list:"
let square n = n * n
let squaredNumbers = List.map square numbers

printfn "Original: %A" numbers
printfn "Squared:  %A" squaredNumbers

// Notice we aren'''t changing the original list. We are creating a new one.
// This is a core principle: favor immutable data and transformation over mutation.
