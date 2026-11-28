# Smart Calculator & Input Guard

A lightweight C# Console application built as part of **Week 1 – C# Programming Fundamentals** to practice safe input handling, core arithmetic, business rule validation, and modern C# language features.

## Overview

The application provides an interactive console menu with two main modes:
1. **Basic Calculation:** Performs standard arithmetic operations (`+`, `-`, `*`, `/`) with division-by-zero protection.
2. **Invoice Calculator:** Calculates discounts (`0%–100%`), applies an optional `16%` tax after discount, computes the final total, and classifies the order into a tier (`Small`, `Medium`, `Large`).

## Key Concepts Practiced

* **Input Guard & Safe Parsing:** Using `string?`, `.Trim()`, `string.IsNullOrWhiteSpace`, and `double.TryParse` instead of unsafe parsing to prevent crashes on empty or invalid input.
* **Business Rules & Validation:** Enforcing positive prices (`> 0`), valid discount ranges (`0–100`), division-by-zero checks, and calculating tax after discount.
* **Enums & Pattern Matching:** Using `MathOperation` and `OrderTier` enums along with `switch` expressions and relational pattern matching (`< 50`, `>= 50 and < 200`).
* **Modular Methods:** Breaking logic into focused helper methods (`RunBasicCalculation`, `RunInvoiceCalculation`, `ReadDouble`, `GetOrderTier`, etc.).

## How to Run

```bash
dotnet run