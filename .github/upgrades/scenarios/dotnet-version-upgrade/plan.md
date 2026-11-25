# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade the workspace's SDK-style Razor Pages project from .NET 9 to .NET 10.
**Scope**: One small modern .NET project, `MVC_Gym.csproj`, with target framework and behavioral compatibility validation.

### Selected Strategy
**All-At-Once** — Upgrade the project in a single atomic operation.
**Rationale**: One SDK-style project with a straightforward modern .NET target framework change.

## Tasks

### 01-prerequisites: Verify .NET 10 prerequisites

Verify that the .NET 10 SDK is installed and that the project does not contain a `global.json` constraint incompatible with .NET 10. Review the current SDK-style project metadata and package references before changing the target framework.

**Done when**: The .NET 10 SDK is available, project prerequisites are compatible, and the project/package baseline is recorded in the task notes.

---

### 02-upgrade-project: Upgrade the Razor Pages project to .NET 10

Update `MVC_Gym.csproj` to target `net10.0`, update package references where required for .NET 10 compatibility, restore dependencies, and resolve all compilation errors and warnings introduced or exposed by the migration. Pay particular attention to the Razor Pages startup pipeline and the existing Entity Framework Core `GymDbcontext` integration.

**Done when**: `MVC_Gym.csproj` targets `net10.0`, dependencies restore successfully, and the project builds with zero errors and zero warnings.

---

### 03-final-validation: Run final build and tests

Run the complete available validation for the upgraded workspace, including a clean build and the available test projects or test commands. Confirm that no dependency conflicts remain and document any runtime behavior that requires manual follow-up.

**Done when**: Final build succeeds without errors or warnings, all discovered tests pass, and remaining non-blocking recommendations are documented.
