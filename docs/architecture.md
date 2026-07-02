# Architecture

The project is structured as a series of standalone F# scripts (`.fsx`), designed to be executed in order. This minimizes setup complexity, allowing the learner to focus purely on the F# language itself.

```mermaid
sequenceDiagram
    participant Learner
    participant Terminal
    participant dotnet_fsi as dotnet fsi
    Learner->>Terminal: dotnet fsi 01-hello-world.fsx
    Terminal->>dotnet_fsi: Execute script
    dotnet_fsi-->>Terminal: Print output
    Terminal-->>Learner: Display "Hello, World!"
```

This sequence demonstrates the simple, direct feedback loop intended by the design. Each script introduces a new concept that builds upon the last, following the learning path outlined in the main `README.md`. The final module contrasts two styles (Foundation vs. Idiomatic) to highlight the practical benefits of the functional approach.
