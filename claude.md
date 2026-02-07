# SignSuite Project Context

## Project Overview
SignSuite is a .NET-based application suite focused on digital signing operations. The project uses modern .NET practices with centralized package and build property management.

## Repository Structure
```
SignSuite/
├── src/
│   └── SignSuite.Enumerator/     # Console application for enumeration tasks
├── tests/
│   └── SignSuite.Enumerator.Tests/  # Unit and integration tests for Enumerator
├── Directory.Build.props           # Centralized MSBuild properties
├── Directory.Packages.props        # Centralized NuGet package versions
├── SignSuite.slnx                 # Solution file
└── compose.yaml                    # Docker Compose configuration
```

## Technology Stack
- **Framework**: .NET 10.0 (net10.0)
- **Language**: C# with latest language features
- **Container**: Docker with Linux target OS
- **Build System**: MSBuild with centralized property management

## Code Standards & Guidelines

### .NET Conventions
- **Target Framework**: net10.0 (set globally in Directory.Build.props)
- **Language Version**: Latest C# features enabled
- **Nullable Reference Types**: Enabled globally - always use nullable annotations
- **Implicit Usings**: Enabled - avoid redundant using statements
- **Deterministic Builds**: Enabled for reproducibility
- **Reference Assemblies**: Generated for incremental build performance

### Project Configuration
- **Central Package Management**: ALL NuGet package versions MUST be defined in `Directory.Packages.props`
- **Never** add `Version` attributes to `<PackageReference>` in `.csproj` files
- **Shared Properties**: Define common MSBuild properties in `Directory.Build.props`
- Project-specific properties (like `OutputType`, `DockerDefaultTargetOS`) remain in individual `.csproj` files

### Coding Style
- Follow standard C# naming conventions (PascalCase for public members, camelCase for private/local)
- Use modern C# idioms: pattern matching, switch expressions, record types where appropriate
- Prefer explicit over implicit when it improves clarity
- Keep methods focused and small
- Use meaningful variable and method names
- Prefer collection expressions and LINQ for data manipulation

### File Organization
- One class per file (except for small nested/helper classes)
- File name should match the primary type name
- Organize using statements (rely on implicit usings when possible)

## Development Workflow

### Building
```bash
dotnet restore                      # Restore NuGet packages
dotnet build SignSuite.slnx         # Build entire solution
dotnet build -c Release             # Build in Release mode
```

### Docker
```bash
docker compose build                # Build container images
docker compose up                   # Run services
```

### Adding Dependencies
1. Add `<PackageVersion Include="PackageName" Version="x.y.z"/>` to `Directory.Packages.props`
2. Add `<PackageReference Include="PackageName"/>` (without Version) to the `.csproj`
3. Run `dotnet restore`

### Creating New Projects
1. New projects automatically inherit settings from `Directory.Build.props`
2. Only override properties when necessary (e.g., `OutputType`, Docker settings)
3. All package references should use centralized versions

### Testing

#### Test Organization
- All test projects MUST be placed under the `tests/` directory
- Test project naming: `<SourceProject>.Tests` (e.g., `SignSuite.Enumerator.Tests`)
- Mirror the `src/` structure in `tests/` for easy navigation

#### Test Project Structure
```
tests/
└── SignSuite.Enumerator.Tests/
    ├── Unit/              # Unit tests (isolated, fast)
    ├── Integration/       # Integration tests (database, external services)
    ├── Fixtures/          # Test fixtures and helpers
    └── TestData/          # Test data files
```

#### Testing Framework & Tools
- **Test Framework**: xUnit (preferred) or NUnit
- **Mocking**: NSubstitute or Moq
- **Assertions**: FluentAssertions (for more readable assertions)
- **Coverage**: Built-in coverage tools (`dotnet test --collect:"XPlat Code Coverage"`)

#### Test Project Setup
1. Create test project:
   ```bash
   dotnet new xunit -n SignSuite.Enumerator.Tests -o tests/SignSuite.Enumerator.Tests
   dotnet sln add tests/SignSuite.Enumerator.Tests
   ```

2. Add project reference to source project:
   ```bash
   dotnet add tests/SignSuite.Enumerator.Tests reference src/SignSuite.Enumerator
   ```

3. Add required test packages to `Directory.Packages.props`:
   ```xml
   <PackageVersion Include="xunit" Version="2.6.6" />
   <PackageVersion Include="xunit.runner.visualstudio" Version="2.5.6" />
   <PackageVersion Include="Microsoft.NET.Test.Sdk" Version="17.9.0" />
   <PackageVersion Include="FluentAssertions" Version="6.12.0" />
   <PackageVersion Include="NSubstitute" Version="5.1.0" />
   <PackageVersion Include="coverlet.collector" Version="6.0.0" />
   ```

#### Running Tests
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run tests for specific project
dotnet test tests/SignSuite.Enumerator.Tests

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test by name
dotnet test --filter "FullyQualifiedName~MyTestMethod"

# Run tests in parallel (default) or sequential
dotnet test --parallel
```

#### Test Naming Conventions
- **Class Names**: `<ClassUnderTest>Tests` (e.g., `DocumentSignerTests`)
- **Method Names**: Use descriptive names following pattern:
  - `MethodName_Scenario_ExpectedResult`
  - Example: `SignDocument_WithValidCertificate_ReturnsSignedDocument`
  - Example: `SignDocument_WithExpiredCertificate_ThrowsInvalidOperationException`

#### Test Structure (Arrange-Act-Assert)
```csharp
[Fact]
public void MethodName_Scenario_ExpectedResult()
{
    // Arrange - Set up test data and dependencies
    var service = new MyService();
    var input = new TestInput();
    
    // Act - Execute the method under test
    var result = service.DoSomething(input);
    
    // Assert - Verify the outcome
    result.Should().NotBeNull();
    result.Value.Should().Be(expectedValue);
}
```

#### Test Categories
Use traits to categorize tests:
```csharp
[Trait("Category", "Unit")]
[Fact]
public void FastIsolatedTest() { }

[Trait("Category", "Integration")]
[Fact]
public void SlowerIntegrationTest() { }
```

Run by category:
```bash
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"
```

#### Testing Best Practices
1. **Isolation**: Each test should be independent and not rely on other tests
2. **Fast**: Unit tests should run in milliseconds; keep integration tests separate
3. **Readable**: Test names and code should clearly express intent
4. **One Assert Per Test**: Focus each test on a single behavior (flexible rule)
5. **Use Test Fixtures**: Share setup code with `IClassFixture<T>` or `ICollectionFixture<T>`
6. **Mock External Dependencies**: Don't hit real databases, APIs, or file systems in unit tests
7. **Test Edge Cases**: Empty inputs, nulls, boundaries, exceptions
8. **Don't Test Framework Code**: Focus on your business logic

#### Integration Test Guidelines
- Use `WebApplicationFactory<T>` for testing ASP.NET Core apps
- Consider using TestContainers for database/service dependencies
- Clean up test data after each test
- Use realistic test data
- Keep integration tests in a separate CI pipeline stage (optional, slower)

#### Code Coverage Goals
- **Minimum**: 70% overall coverage
- **Target**: 80%+ for business logic
- **Critical Paths**: 100% for security, signing, validation logic
- Don't chase 100% blindly - focus on meaningful coverage

#### Continuous Integration
Tests should:
- Run on every commit/PR
- Fail the build if any test fails
- Report coverage metrics
- Run in a clean environment (no shared state)

## Important Constraints

### MSBuild Property Conditions
- Conditions on `<PropertyGroup>` elements are valid
- Conditions directly on property elements (like `<Nullable Condition="...">`) may cause errors
- When in doubt, use separate `<PropertyGroup>` blocks with conditions

### Package Management
- Central package management is ENABLED via `<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>`
- All package versions MUST be centralized
- If a project needs a specific version different from the global one, discuss the architectural decision first

## AI Assistant Guidelines

When working on this codebase:

1. **Minimal Changes**: Prefer non-breaking, focused changes. Don't refactor unrelated code.

2. **Build Validation**: After any change, mention relevant validation steps:
   - `dotnet restore` for dependency changes
   - `dotnet build` for code changes
   - Check for compiler warnings and errors

3. **File Changes**: When proposing edits:
   - State the exact file path
   - Show only the changed sections with context
   - Explain WHY the change is needed

4. **Don't Invent**: 
   - Don't reference files, packages, or APIs that don't exist in the repo
   - If information is missing, ask ONE clear question

5. **Safety First**:
   - For breaking changes, list risks and rollback steps
   - For API changes, consider backward compatibility
   - For dependency updates, check for breaking changes in release notes

6. **Commit Style**: Use conventional commit format:
   - `feat: ` for new features
   - `fix: ` for bug fixes
   - `chore: ` for tooling/config changes
   - `refactor: ` for code improvements
   - `docs: ` for documentation

7. **Testing**: 
   - When adding functionality, include corresponding tests under `tests/` directory
   - Suggest test cases covering: happy path, edge cases, error conditions
   - Follow Arrange-Act-Assert pattern
   - Use descriptive test names: `MethodName_Scenario_ExpectedResult`

8. **Properties & Configuration**:
   - Shared settings → `Directory.Build.props`
   - Package versions → `Directory.Packages.props`
   - Project-specific settings → individual `.csproj` files

## Current State & Context

### Existing Projects
- **SignSuite.Enumerator**: Console application (currently minimal "Hello World" implementation)
  - Framework: net10.0
  - Type: Executable
  - Docker: Linux target OS
  - Status: Early stage, ready for feature implementation

### Build Configuration
- Deterministic builds enabled for CI/CD reproducibility
- Path mapping configured to normalize source paths in PDBs
- Reference assemblies generated to improve incremental build performance
- All settings use conditions to allow project-level overrides

## Questions to Ask Before Major Changes

1. **Architecture**: Does this change align with the SignSuite's purpose (digital signing operations)?
2. **Dependencies**: Is this a well-maintained, secure package with no known CVEs?
3. **Breaking Changes**: Will this affect existing APIs or contracts?
4. **Testing**: What's the test strategy for this change?
5. **Performance**: Could this impact build time, runtime performance, or container size?

## Useful Commands Reference

```bash
# Build
dotnet clean
dotnet restore
dotnet build
dotnet build -c Release

# Run
dotnet run --project src/SignSuite.Enumerator

# Test
dotnet test                                      # Run all tests
dotnet test --collect:"XPlat Code Coverage"     # Run with coverage
dotnet test --filter "Category=Unit"            # Run only unit tests
dotnet test --logger "console;verbosity=detailed"

# Docker
docker compose build
docker compose up
docker compose down

# Solution management
dotnet sln SignSuite.slnx list
dotnet sln SignSuite.slnx add <project-path>

# Package management
dotnet list package
dotnet list package --outdated
dotnet list package --vulnerable
```

---

**Last Updated**: 2026-02-07  
**Maintained by**: SignSuite Team

