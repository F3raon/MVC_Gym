# 02-upgrade-project: Upgrade the Razor Pages project to .NET 10

Update `MVC_Gym.csproj` to target `net10.0`, update package references where required for .NET 10 compatibility, restore dependencies, and resolve all compilation errors and warnings introduced or exposed by the migration. Pay particular attention to the Razor Pages startup pipeline and the existing Entity Framework Core `GymDbcontext` integration.

**Done when**: `MVC_Gym.csproj` targets `net10.0`, dependencies restore successfully, and the project builds with zero errors and zero warnings.
