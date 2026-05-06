# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

**Build:**
```
dotnet build Transformer.sln
```
Or open `Transformer.sln` in Visual Studio 2022 and use Ctrl+Shift+B. The solution targets **x86** (required for native DLL dependencies in the Communication project).

**Run:**
```
dotnet run --project Transformer\Transformer.csproj
```
Requires a SQL Server instance. The connection string is set in `Transformer/Program.cs` — update `Server=HP` to your SQL Server instance name/IP.

**Database setup:**
```
# In Visual Studio Package Manager Console, with Transformer.Infrastructure as default project:
Add-Migration <MigrationName>
Update-Database
```
See `MIGRATION_INSTRUCTIONS.md` for full database setup steps.

**No automated test suite exists** — testing is manual via the UI.

## Architecture

The solution has 5 projects following a layered/DDD architecture:

| Project | Role |
|---|---|
| `Transformer` | WinForms UI — forms, entry point, DI composition root |
| `Transformer.Application` | Services, DTOs, repository interfaces |
| `Transformer.Domain` | Business entities |
| `Transformer.Infrastructure` | EF Core DbContext, repository implementations, migrations |
| `Communication` | VB.NET library for hardware instrument communication |

**Data flow:**
```
WinForms Forms → Application Services → Repository Interfaces
                                          ↓
                                   Infrastructure Repositories → AppDbContext → SQL Server

Hardware Instruments → Communication Library (native DLLs: tmctl.dll, ModComTCP.dll) → WinForms Forms
```

**DI setup** is in `Transformer/Program.cs`. Services, repositories, and DbContext are all registered there. The main shell is `ModernMainForm` with sidebar navigation; individual test/report forms are loaded inside it.

**Communication project** wraps native DLLs for physical test instruments (insulation tester, power analyser, ratio meter, resistance meter, temperature scanner). This project is VB.NET and must stay x86.

## Key Domain Concepts

The app manages electrical **transformer testing**. Core test types (each with its own entity, repository, and form):
- `WindingResistanceTest` — winding resistance measurements
- `VoltageRatioTest` — voltage ratio / turns ratio
- `InsulationTest` — insulation resistance
- `NoLoadLossTest` / `LoadLossTest` — power loss tests
- `InducedOverVoltageTest` / `HighVoltageTest` — dielectric tests
- `TemperatureRiseTest` — thermal tests

Master data entities (`TypeMaster`, `PhaseMaster`, `VectorMaster`, `ConnectionMaster`, `MetalMaster`, `Lot`) configure the test parameters per transformer specification.

`AppDbContext` in `Transformer.Infrastructure` has 35+ DbSets covering all test types and master data. When adding a new test type, update: Domain entity → Application interface + service + DTO → Infrastructure repository + DbContext registration → UI form.

## UI Framework

Uses **MaterialSkin 2.3.1** for Material Design theming. Form controls should use `MaterialSkin` variants (e.g., `MaterialButton`, `MaterialTextBox`) rather than standard WinForms controls to stay consistent with the existing style.

Reports use **ReportViewerCore.WinForms** (RDLC reports).
