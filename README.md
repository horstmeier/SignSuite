# SignSuite

A modern .NET application suite for digital signing operations.

## Overview

SignSuite provides tools and libraries for digital signing workflows, starting with the SignSuite.Enumerator component for file system enumeration with advanced globbing support.

## Project Structure

```
SignSuite/
├── src/                    # Source code
│   └── SignSuite.Enumerator/
├── tests/                  # Test projects
│   └── SignSuite.Enumerator.Tests/
├── docs/                   # Documentation
├── Directory.Build.props   # Centralized MSBuild properties
├── Directory.Packages.props # Centralized NuGet package versions
└── claude.md              # AI assistant context and guidelines
```

## Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) or later
- Docker (optional, for containerized deployment)

## Getting Started

### Build

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Build for release
dotnet build -c Release
```

### Run

```bash
# Run the Enumerator
dotnet run --project src/SignSuite.Enumerator
```

### Test

```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run only unit tests
dotnet test --filter "Category=Unit"
```

### Docker

```bash
# Build container images
docker compose build

# Run services
docker compose up

# Stop services
docker compose down
```

## Features

### SignSuite.Enumerator

- Fast file system enumeration with glob pattern support
- Cross-platform (Windows, Linux, macOS)
- Security-focused with symlink loop detection
- Support for multiple include/exclude patterns
- Configurable traversal depth and result limits

See [docs/GLOBBING.md](docs/GLOBBING.md) for glob pattern documentation.

## Development

### Code Standards

- Target Framework: .NET 10.0
- Language: C# with latest features
- Nullable reference types enabled
- Implicit usings enabled
- Follow conventional commit messages

### Central Package Management

This project uses centralized package version management:

- **Add packages**: Define versions in `Directory.Packages.props`, reference without version in `.csproj` files
- **Update packages**: Modify versions in `Directory.Packages.props`
- All projects share the same package versions by default

### Build Configuration

Global build properties are centralized in `Directory.Build.props`:

- Deterministic builds enabled for reproducibility
- Reference assemblies generated for faster incremental builds
- Path mapping for normalized PDB paths

### Testing

- Tests are located under the `tests/` directory
- Use xUnit as the test framework
- Follow the Arrange-Act-Assert pattern
- Test naming: `MethodName_Scenario_ExpectedResult`

See `claude.md` for comprehensive development guidelines.

## Project Organization

### Directory.Build.props

Contains shared MSBuild properties for all projects:
- Target framework (net10.0)
- Language version (latest)
- Nullable reference types
- Deterministic build settings

### Directory.Packages.props

Centralized NuGet package version management. All package versions are defined here, and individual projects reference packages without specifying versions.

### AI Assistant Integration

This project includes configuration for AI coding assistants:

- **Claude**: See `claude.md` for project context and guidelines
- **GitHub Copilot**: 
  - VS Code: Type `copilot-prompt` to insert the prompt
  - JetBrains Rider: Type `copilot-prompt` or `copilot-prompt-short` to insert prompts
  - See `.idea/README-Copilot-LiveTemplates.md` for details

## Contributing

1. Follow the code standards outlined in `claude.md`
2. Write tests for new features
3. Ensure all tests pass before submitting
4. Use conventional commit messages
5. Keep changes minimal and focused

## License

TBD

## Contact

TBD

