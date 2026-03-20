# ECE2310_FinalProject_PoolBoyIndustries

**Course:** ECE 2310.1 — Introduction to Object-Oriented Programming  
**Institution:** Cal Poly Pomona  
**Instructor:** Prof. Mei Klein  
**Student:** Mike Plata  

---

## Overview

A C# Windows Forms application that simulates a pool maintenance company called **Pool Boy Industries**. The app builds a set of community pools at fixed coordinates, then dispatches a maintenance crew to service each pool in nearest-neighbor order — updating each pool's water temperature along the way.

---

## Features

- **Build Pools** — Instantiates 7 `Pool` objects at hardcoded coordinates with randomized starting temperatures (98–104 °F). A message box confirms each pool as it is added.
- **Service Pools** — The `MaintenanceCrew` visits every pool using a greedy nearest-neighbor traversal (Euclidean distance). For each pool it shows the temperature before and after the service visit.
- **Reset Service List** — Clears the service log, resets the crew to the maintenance room at the origin (0, 0), and re-enables the *Service Pools* button.

---

## Class Structure

| Class | Responsibility |
|---|---|
| `Pool` | Represents a single pool; holds a `Location`, a `Temperature`, and an auto-incrementing `idNumber`. |
| `Location` | Stores an (x, y) integer coordinate pair. |
| `Temperature` | Stores a numeric degree and a scale string (always `"F"`). |
| `MaintenanceCrew` | Finds the nearest unvisited pool, moves to it, updates its temperature, and maintains a serviced-pools list. |
| `Utility` | Static helpers: `GetRandomTemp()` and `PoolIdToPoolLabel()` (int → letter A–G). |
| `frmPoolBoyIndustries` | Windows Form; wires the three buttons to the above logic and displays results in a `RichTextBox`. |

---

## Pool Locations

| Pool | X | Y |
|------|---|---|
| A    | 4 | 8 |
| B    | 1 | 3 |
| C    | 4 | 2 |
| D    | 13| 1 |
| E    | 12| 9 |
| F    | 10| 5 |
| G    | 6 | 6 |

---

## How to Run

1. Open the solution in **Visual Studio** (Windows).
2. Ensure the project targets **.NET Framework** (Windows Forms is required).
3. Press **F5** to build and run.
4. Click **Build Pools** → **Service Pools** → **Reset Service List** in order.

> **Note:** The Windows Form designer file (`frmPoolBoyIndustries.Designer.cs`) and project file (`.csproj`) are not included in this repo — they were lost with the original solution. You will need to recreate the form in the Visual Studio designer, adding:
> - A `RichTextBox` named `richTxtBxServiceList` (right panel)
> - Three `Button` controls: `btnBuildPools`, `btnServicePools` (initially disabled), `btnResetServiceList` (initially disabled)

---

## Nearest-Neighbor Algorithm

The `MaintenanceCrew.MoveToNextPool()` method uses a greedy nearest-neighbor strategy:

1. On the **first** call, distance is measured from the maintenance room at origin `(0, 0)`.
2. On **subsequent** calls, distance is measured from the last serviced pool.
3. Already-serviced pools are skipped via `servicedPools.Contains()`.
4. Distance is computed with the standard Euclidean formula: `√((x₂−x₁)² + (y₂−y₁)²)`.

---

## Notes

- `poolCount` is a `static` field on `Pool`, so it persists across instances for the lifetime of the application.
- Temperature updates use `Random.Next(98, 105)` — upper bound is exclusive, so the range is **98–104 °F**.
- The `Utility.PoolIdToPoolLabel()` dictionary supports up to 7 pools (A–G).
