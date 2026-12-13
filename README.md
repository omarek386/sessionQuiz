<div align="center">

<!-- Header Banner -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:21384A,50:396685,100:79ADAD&height=210&section=header&text=sessionQuiz&fontSize=54&fontColor=FFFFFF&fontAlignY=38&desc=C%23%20%26%20.NET%2010%20Progressive%20Console%20Exercises&descAlignY=59&descSize=17&animation=fadeIn" width="100%" alt="sessionQuiz Header Banner" />

<br />

<!-- Tech Stack Badges -->
<p>
  <img src="https://img.shields.io/badge/.NET-10.0-396685?style=for-the-badge&logo=dotnet&logoColor=FFFFFF&labelColor=21384A" alt=".NET 10.0" />
  <img src="https://img.shields.io/badge/Language-C%23-396685?style=for-the-badge&labelColor=21384A" alt="C#" />
  <img src="https://img.shields.io/badge/Projects-4%20Console%20Apps-79ADAD?style=for-the-badge&labelColor=21384A" alt="4 Console Apps" />
  <img src="https://img.shields.io/badge/Solution-.slnx-79ADAD?style=for-the-badge&labelColor=21384A" alt="SLNX Solution" />
</p>

<p>
  <a href="#overview">Overview</a> •
  <a href="#implemented-exercises">Exercises</a> •
  <a href="#tech-stack">Tech Stack</a> •
  <a href="#project-structure">Project Structure</a> •
  <a href="#getting-started">Getting Started</a> •
  <a href="#author">Author</a>
</p>

</div>

---

## Overview

**sessionQuiz** is a multi-project `.NET 10.0` C# solution (`sessionQuiz.slnx`) containing four progressive console applications (`level1` through `level4`). Each project practices core C# programming fundamentals—console I/O, conditionals, loops, arrays, lists, and helper methods—using only the .NET Base Class Library with no external packages.

---

## Implemented Exercises

Every item below reflects only what is currently implemented in the repository's source files.

### Level 1 — Basics & Console I/O (`quiz/Program.cs`)
- **Even or Odd Checker** *(interactive)*: Reads an integer from standard input (`Console.ReadLine`) and prints whether it is even or odd.
- **Array Sum**: Sums a predefined 5-element integer array (`{ 1, 2, 3, 4, 5 }`) using a `foreach` loop and prints the total.
- **Greeting Method** *(interactive)*: Prompts for the user's name and prints `Hello, <name>` via `sayHelloUser(string name)`.

### Level 2 — Loops, Filtering & Conditionals (`level2/Program.cs`)
- **Largest Number Finder**: Finds and prints the largest value in a predefined integer array using `getLargestNum(int[] nums)`.
- **Conditional Number Transform** *(interactive)*: Prompts the user to enter 5 integers, replaces values greater than `10` with `(int)Math.Sqrt(number)` while leaving other values unchanged, and prints the comma-separated results.
- **Even Number Filter**: Iterates over a predefined array (`1`–`10`) and prints only even numbers.
- **FizzBuzz (`1`–`50`)**: Prints numbers from `1` to `50`, substituting `"Fizz"` for multiples of 3, `"Buzz"` for multiples of 5, and `"FizzBuzz"` for multiples of both.

### Level 3 — Numeric Algorithms (`level 3/Program.cs`)
- **Sum & Average Calculator**: Computes and prints the sum and floating-point average of `{ 1, 2, 3, 4, 5 }` via `calculateSumAndAverage(int[] numbers)`.
- **Largest Odd Number**: Scans `{ 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }` for the largest odd value, or prints `"No odd numbers"` if none exist.
- **Prime Number Checker**: Evaluates whether an integer (invoked with `29`) is prime using trial division up to `Math.Sqrt(number)` via `checkIsPrime(int number)`.

> **Note:** A fourth prompt comment in `level 3/Program.cs` (palindrome check) is present as a placeholder comment and has not yet been implemented.

### Level 4 — Manual Aggregations & Collections (`level4/Program.cs`)
- **Manual Array Statistics**: Computes largest value, smallest value, sum, and average (without LINQ `Min`/`Max`) via `getNumbersStatus(int[] numbers)` on `{ 1, 4, 6, 7, 345, 7456, -33, 435 }`.
- **Extract Even Numbers**: Filters an integer array into a new `int[]` of even numbers and prints the result via `extractEvenNumbers(int[] numbers)`.
- **Longest Name Finder**: Iterates over a `List<string>` initialized with a C# collection expression and prints the longest string via `extractThelongestName(List<string> names)`.

---

## Tech Stack

| Layer | Technology | Details |
| :--- | :--- | :--- |
| **Language** | C# | `ImplicitUsings` and `Nullable` enabled across all projects |
| **Runtime / Target** | .NET 10.0 (`net10.0`) | Console executables (`OutputType: Exe`) using `Microsoft.NET.Sdk` |
| **Solution Format** | `.slnx` | XML-based .NET solution file (`sessionQuiz.slnx`) |
| **Dependencies** | None | .NET Base Class Library only (no NuGet packages) |

---

## Project Structure

```text
sessionQuiz/
├── sessionQuiz.slnx          # Solution file referencing all 4 console projects
├── quiz/
│   ├── level1.csproj         # Level 1 project configuration (net10.0, namespace: quiz)
│   └── Program.cs            # Level 1 exercises (even/odd, array sum, greeting)
├── level2/
│   ├── level2.csproj         # Level 2 project configuration (net10.0, namespace: level2)
│   └── Program.cs            # Level 2 exercises (largest num, transform, evens, FizzBuzz)
├── level 3/
│   ├── level3.csproj         # Level 3 project configuration (net10.0, RootNamespace: level_3)
│   └── Program.cs            # Level 3 exercises (sum/average, largest odd, prime check)
└── level4/
    ├── level4.csproj         # Level 4 project configuration (net10.0, namespace: level4)
    └── Program.cs            # Level 4 exercises (manual stats, extract evens, longest name)
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (required for `net10.0` and `.slnx` solution support)

### 1. Clone the Repository

```bash
git clone https://github.com/omarek386/sessionQuiz.git
cd sessionQuiz
```

### 2. Build the Solution

```bash
dotnet build sessionQuiz.slnx
```

### 3. Run Individual Levels

Each level is a standalone console executable and can be run directly with `dotnet run`:

```bash
# Level 1 (interactive: prompts for a number and your name)
dotnet run --project quiz/level1.csproj

# Level 2 (interactive: prompts for 5 integers)
dotnet run --project level2/level2.csproj

# Level 3 (runs with predefined inputs — quotes required due to space in folder name)
dotnet run --project "level 3/level3.csproj"

# Level 4 (runs with predefined inputs)
dotnet run --project level4/level4.csproj
```

Alternatively, open `sessionQuiz.slnx` in Visual Studio, JetBrains Rider, or VS Code with C# Dev Kit to build and debug individual projects.

---

## Author

**Omar Khalifa**  
Mobile & Full-Stack Developer · Alexandria, Egypt

<p>
  <a href="https://omarkhalifa.me">
    <img src="https://img.shields.io/badge/Portfolio-omarkhalifa.me-396685?style=for-the-badge&labelColor=21384A" alt="Portfolio" />
  </a>
  <a href="https://linkedin.omarkhalifa.me">
    <img src="https://img.shields.io/badge/LinkedIn-linkedin.omarkhalifa.me-396685?style=for-the-badge&labelColor=21384A" alt="LinkedIn" />
  </a>
  <a href="mailto:omar@omarkhalifa.me">
    <img src="https://img.shields.io/badge/Email-omar%40omarkhalifa.me-79ADAD?style=for-the-badge&labelColor=21384A" alt="Email" />
  </a>
</p>

---

<!-- Footer Banner -->
<img src="https://capsule-render.vercel.app/api?type=waving&color=0:79ADAD,50:396685,100:21384A&height=120&section=footer" width="100%" alt="sessionQuiz Footer Banner" />
