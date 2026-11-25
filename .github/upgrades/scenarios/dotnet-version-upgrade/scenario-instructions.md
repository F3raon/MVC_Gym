# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **Scope**: Workspace project(s)

## Strategy
- **Selected**: All-At-Once
- **Rationale**: Single SDK-style modern .NET project with a straightforward target framework upgrade.

### Execution Constraints
- Upgrade the project in one atomic operation.
- Update target framework and package references together.
- Restore dependencies and build after the upgrade.
- Fix all compilation errors and warnings before completion.
- Run the available test suite and perform final validation.
