# F# Foundations

A beginner-focused repository providing a structured, step-by-step introduction to the core concepts of the F# language.

This project follows a "bridge and evolve" philosophy. We start with concepts familiar to those from imperative backgrounds (like C# or Python) and use them as a bridge to introduce more powerful, idiomatic functional patterns.

```mermaid
graph TD
    A[1. Hello World] --> B[2. Value Bindings];
    B --> C[3. Functions];
    C --> D[4. Control Flow];
    D --> E[5. Imperative Loops];
    E --> F[6. Functional Iteration];
    F --> G[7. Pipelines];
    G --> H[8. Culminating Example];
```

## Concepts Covered

*   Value Bindings (Immutability)
*   Basic Data Types (`int`, `string`, `bool`)
*   Function Definitions
*   Control Flow (`if/else`)
*   Imperative Iteration (`for` loops)
*   Functional Iteration (`List.map`, `List.iter`)
*   The Pipeline Operator (`|>`)

## How to Run

1.  Install the [.NET SDK](https://dotnet.microsoft.com/download).
2.  Clone this repository.
3.  Navigate to the `src` directory.
4.  Run any script file using the `dotnet fsi` command:

```sh
dotnet fsi <script-name>.fsx
```
For example:
```sh
dotnet fsi 01-hello-world.fsx
```

## References

*   [F# Documentation](https://docs.microsoft.com/en-us/dotnet/fsharp/)
*   [F# for Fun and Profit](https://fsharpforfunandprofit.com/)
