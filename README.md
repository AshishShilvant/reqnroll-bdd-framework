# DSG Automation Framework

A production-style BDD test automation framework built with **ReqNRoll** and **C# (.NET 8)**, demonstrating real-world patterns used in enterprise QA engineering for Windows Service / ETL platforms.

[![CI](https://github.com/AshishShilvant/reqnroll-bdd-framework/actions/workflows/ci.yml/badge.svg)](https://github.com/AshishShilvant/reqnroll-bdd-framework/actions)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![ReqNRoll](https://img.shields.io/badge/ReqNRoll-2.1-brightgreen)
![NUnit](https://img.shields.io/badge/NUnit-4.1-success)

---

## What This Demonstrates

This framework reflects real ownership patterns from production QA engineering — not a tutorial project:

| Pattern | Implementation |
|---|---|
| **Clean project separation** | `Core` (shared utilities) vs `Features` (BDD tests) |
| **Environment-aware config** | `appsettings.json` + per-environment overrides + CI env vars |
| **Structured logging** | Serilog with console + rolling file sinks |
| **Retry & polling utilities** | `RetryHelper` with configurable attempts, delay, and `WaitUntil` |
| **File comparison** | `FileHelper.CompareFiles` with line-level diff reporting |
| **Date-suffixed filenames** | `{CURRENT_DATE}` placeholder resolution for dynamic output files |
| **Execution order validation** | Asserting `Consolidate()` runs before `TryBackupFile()` |
| **Tagged test filtering** | `@smoke`, `@regression`, `@negative`, `@file-provider`, `@backup` |
| **CI/CD ready** | GitHub Actions workflow with tag-based test selection and artifact upload |

---

## Project Structure

```
DSG.Automation.sln
│
├── src/
│   ├── DSG.Automation.Core/               # Shared framework layer
│   │   ├── Config/
│   │   │   ├── FrameworkConfig.cs         # Strongly-typed config model
│   │   │   └── ConfigurationManager.cs    # Singleton config loader with env overrides
│   │   └── Utilities/
│   │       ├── FrameworkLogger.cs         # Serilog initialisation
│   │       ├── RetryHelper.cs             # Retry, async retry, WaitUntil
│   │       └── FileHelper.cs              # File ops, date suffix, comparison
│   │
│   └── DSG.Automation.Features/           # BDD test layer
│       ├── Features/
│       │   ├── DataProviderOutput.feature  # Provider output validation scenarios
│       │   └── BackupConsolidation.feature # Backup ordering & integrity scenarios
│       ├── StepDefinitions/
│       │   ├── DataProviderSteps.cs
│       │   └── BackupSteps.cs
│       ├── Hooks/
│       │   ├── AssemblyHooks.cs           # [BeforeTestRun] / [AfterTestRun]
│       │   └── ScenarioHooks.cs           # [BeforeScenario] / [AfterScenario]
│       ├── Support/
│       │   └── TestContext.cs             # Shared scenario state (DI-injected)
│       ├── reqnroll.json                  # ReqNRoll configuration
│       ├── appsettings.json               # Default config (DEV)
│       └── appsettings.ci.json            # CI overrides
│
└── .github/
    └── workflows/
        └── ci.yml                         # GitHub Actions — smoke + regression
```

---

## Tech Stack

- **ReqNRoll 2.1** — BDD framework (successor to SpecFlow)
- **NUnit 4** — Test runner
- **FluentAssertions** — Readable assertion syntax
- **Serilog** — Structured logging (console + rolling file)
- **Microsoft.Extensions.Configuration** — JSON config with environment overrides
- **RestSharp** — HTTP client for API provider scenarios
- **.NET 8** — Target framework

---

## Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022+ or JetBrains Rider (ReqNRoll plugin recommended)

### Run locally

```bash
# Clone
git clone https://github.com/AshishShilvant/reqnroll-bdd-framework.git
cd reqnroll-bdd-framework

# Restore and build
dotnet restore DSG.Automation.sln
dotnet build DSG.Automation.sln

# Run smoke tests only
dotnet test src/DSG.Automation.Features --filter "Category=smoke"

# Run full suite
dotnet test src/DSG.Automation.Features

# Run specific tag
dotnet test src/DSG.Automation.Features --filter "Category=file-provider"
```

### Override environment via env variable

```bash
# Windows
set TEST_ENVIRONMENT=CI
dotnet test src/DSG.Automation.Features

# Linux / macOS
TEST_ENVIRONMENT=CI dotnet test src/DSG.Automation.Features
```

---

## Key Design Decisions

**Why `Core` separate from `Features`?**
Utility code (config, logging, retry, file helpers) should be reusable across multiple test projects without pulling in BDD dependencies. `Core` has zero Reqnroll references.

**Why singleton config with environment override?**
Mirrors how production services load config — base file for defaults, environment-specific overlay, CI environment variables at the top. No hardcoded values anywhere.

**Why `RetryHelper.WaitUntil` instead of `Thread.Sleep`?**
Fixed sleeps make test suites brittle and slow. Polling with a timeout fails fast on success and gives a clear timeout message on failure — useful for async provider output scenarios.

**Why execution order assertions in `BackupSteps`?**
This pattern comes from a real production defect where `TryBackupFile()` ran before `Consolidate()`, causing data loss. The test explicitly verifies the contract, not just the outcome.

---

## Author

**Ashish Shilvant** — Specialist Test Automation Engineer  
14+ years in QA · BFSI domain · ReqNRoll / SpecFlow (C#) · Selenium / Java  
[LinkedIn](https://linkedin.com/in/ashish-shilvant) · [GitHub](https://github.com/AshishShilvant)
