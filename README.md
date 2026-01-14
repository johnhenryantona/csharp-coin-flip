# csharp-coin-flip

A simple C# console application that simulates a coin flip using random number generation and demonstrates the ternary conditional operator.

## Description

This program simulates flipping a coin and displays the result as either "Heads" or "Tails". It demonstrates:
- Random number generation with the `Random` class
- The ternary conditional operator (`? :`) for concise conditional logic
- Binary outcome simulation (0 or 1)

## How It Works

1. Generates a random number: either 0 or 1
2. Uses the ternary operator to map:
   - `0` → "Heads"
   - `1` → "Tails"
3. Displays the result to the console

## How to Run

```bash
dotnet run
```

## Example Output

```
Coin flip result: Heads
```

or

```
Coin flip result: Tails
```

*Note: The result is random and will vary each time you run the program.*

## Concepts Demonstrated

- **Random Class**: Generating random integers within a range
- **Random.Next()**: Using `Next(0, 2)` to generate 0 or 1 (exclusive upper bound)
- **Ternary Operator**: Compact if-else syntax `condition ? valueIfTrue : valueIfFalse`
- **Binary Simulation**: Modeling two-outcome scenarios

## Ternary Operator Syntax

```csharp
string result = flip == 0 ? "Heads" : "Tails";
```

This is equivalent to:
```csharp
string result;
if (flip == 0)
    result = "Heads";
else
    result = "Tails";
```

## Real-World Applications

This pattern is used in:
- Game development (random events, loot drops)
- Decision-making simulations
- A/B testing scenarios
- Binary state modeling
- Randomized algorithms
- Fair selection processes
