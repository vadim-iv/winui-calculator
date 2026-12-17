# Calculator

A modern Windows desktop calculator built with C# and WinUI 3. It combines a text-based expression evaluator with an interactive standard calculator in a single application.

The project was developed as part of a university course on visual programming, with a focus on C# fundamentals, string manipulation, event-driven programming, and desktop UI design.

## Features

### Standard Calculator

- Addition, subtraction, multiplication, and division
- Decimal and negative numbers
- Sign toggling, backspace, and clear
- Sequential calculations and repeated equals operations
- Expression and result displays
- Error handling and input validation

### Expression Calculator

- Enter a mathematical expression directly as text (e.g. `3.65 * 0.25`)
- Extract operands and operators using string manipulation
- Support for both dot and comma decimal separators
- Validation of invalid expressions and division by zero
- Calculate and reset actions

### User Interface

- Custom WinUI 3 styles and theme-aware colors
- Responsive layout with a resizable application window
- Navigation between the two calculator modes

## Tech Stack

- **C#** — application logic
- **.NET** — application platform
- **WinUI 3 / Windows App SDK** — Windows desktop UI
- **XAML** — layouts, styles, and resources
- **Visual Studio** — development environment

## Architecture

The project separates calculation logic from the user interface:

| Component | Responsibility |
| --- | --- |
| `CalculatorService.cs` | Parses and validates expressions, performs arithmetic, and returns results or error messages. |
| `ExpressionPage.xaml.cs` | Handles text input, calculation requests, and result presentation. |
| `StandardPage.xaml.cs` | Manages calculator input, pending operations, repeated calculations, and display state. |
| `MainPage.xaml` / `MainPage.xaml.cs` | Hosts the calculator modes and handles navigation. |
| `App.xaml` / `App.xaml.cs` | Initializes the application, configures the window, and manages application-level resources. |

XAML files define the interface and styles, while C# code-behind files handle user interactions. Both calculator modes reuse the same calculation service.

## Getting Started

### Prerequisites

- Windows 10 or Windows 11 compatible with the project's Windows App SDK version
- Visual Studio with WinUI application development tools installed
- The .NET SDK required by the project

### Run locally

1. Clone this repository or download its source code.
2. Open the solution in Visual Studio.
3. Restore NuGet dependencies if prompted.
4. Build the solution.
5. Press **F5** to launch the application.

The project is configured as an unpackaged WinUI 3 application. If necessary, select the unpackaged launch profile in Visual Studio.

## Example Expressions

| Expression | Result |
| --- | --- |
| `3.65*0.25` | `0.9125` |
| `12+8` | `20` |
| `-5+2` | `-3` |
| `-5--3` | `-2` |
| `2,5*4` | `10` |
| `10/0` | Error |

The expression evaluator supports two operands and one arithmetic operator at a time. It is not a general-purpose mathematical expression parser.

## Learning Objectives

- Understand the structure and lifecycle of a Windows desktop application.
- Practice C# string manipulation, numeric parsing, and validation.
- Handle UI events and manage calculator state.
- Separate reusable business logic from presentation code.
- Build a consistent, visually polished interface using XAML.
