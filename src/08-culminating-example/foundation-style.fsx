// Step 8: Culminating Example (Foundation Style)
//
// GOAL: Given a list of numbers, create a list of strings,
// labelling each number as "even" or "odd".
//
// This version uses the basic, foundational concepts we learned first,
// including a `for` loop and a mutable variable. This style will be
// familiar to programmers coming from imperative languages like C# or Java.

// Use `let mutable` to declare a variable that can be changed.
let mutable resultList = []
let numbers = [ 1; 2; 3; 4; 5; 6; 7; 8 ]

// A classic `for` loop to iterate through the numbers.
for num in numbers do
    let label =
        if num % 2 = 0 then
            sprintf "%d is even" num
        else
            sprintf "%d is odd" num
    // We mutate `resultList` by creating a new list with the new element
    // appended to the front. This is inefficient.
    resultList <- label :: resultList

// The list is built backwards, so we need to reverse it at the end.
let finalResult = List.rev resultList

printfn "Foundation Style Result: %A" finalResult

// While this works, it has several drawbacks:
// 1. **Mutability:** `resultList` can be changed, which can lead to bugs.
// 2. **Verbosity:** It takes many lines to express a simple transformation.
// 3. **Inefficiency:** Appending to a list like this and reversing is not optimal.
