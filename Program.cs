/*
Coin Flip Simulator
Demonstrates random number generation and the ternary conditional operator
by simulating a coin flip that results in either "Heads" or "Tails".
*/

// Create a Random instance for generating random values
Random coin = new Random();

// Generate a random number (0 or 1) to simulate a coin flip
// Next(0, 2) returns 0 or 1 (upper bound is exclusive)
// 0 represents Heads, 1 represents Tails
int flip = coin.Next(0, 2);

// Use ternary operator to convert numeric result to string
// Syntax: condition ? valueIfTrue : valueIfFalse
// This is a concise alternative to if-else statements
string result = flip == 0 ? "Heads" : "Tails";

// Display the result of the coin flip
Console.WriteLine($"Coin flip result: {result}");