# SignSuite.Enumerator Tests

Comprehensive test suite for the `FileSystemEnumerator` class with focus on glob pattern matching, security, and performance.

## Test Structure

```
tests/SignSuite.Enumerator.Tests/
├── Unit/
│   ├── FileSystemEnumeratorTests.cs              # Core functionality tests
│   ├── FileSystemEnumeratorIntegrationTests.cs   # Real-world scenario tests
│   └── FileSystemEnumeratorSecurityTests.cs      # Security-focused tests
├── Fixtures/
│   └── TemporaryFileSystemFixture.cs             # Test file system setup
└── TestData/                                     # (Reserved for test data files)
```

## Test Categories

### Unit Tests (FileSystemEnumeratorTests.cs)
**84 total tests** covering:

#### Constructor Validation (6 tests)
- ✅ Valid absolute path acceptance
- ✅ Null/empty/whitespace rejection
- ✅ Relative path rejection
- ✅ Non-existent directory detection

#### Pattern Validation (9 tests)
- ✅ Valid relative pattern acceptance
- ✅ Absolute path rejection (Unix, Windows, UNC)
- ✅ Parent directory traversal prevention
- ✅ Null/empty pattern rejection

#### Basic Enumeration (6 tests)
- ✅ Include pattern requirement enforcement
- ✅ Single and multiple include patterns
- ✅ Single and multiple exclude patterns
- ✅ Include/exclude combination

#### Glob Pattern Support (7 tests)
- ✅ `*` wildcard (match any characters)
- ✅ `?` wildcard (match single character)
- ✅ `[abc]` character sets
- ✅ `[a-z]` character ranges
- ✅ `[!abc]` negated character sets
- ✅ `**` recursive directory matching
- ✅ Specific subdirectory targeting

#### Complex Patterns (2 tests)
- ✅ Complex include/exclude combinations
- ✅ Overlapping patterns (exclude precedence)

#### Streaming Behavior (2 tests)
- ✅ Immediate yielding (lazy evaluation)
- ✅ Multiple enumeration support

#### Edge Cases (6 tests)
- ✅ Empty directories
- ✅ No matching files
- ✅ Hidden files
- ✅ Absolute path returns
- ✅ Deep nesting
- ✅ Spaces in filenames
- ✅ Special characters

### Integration Tests (FileSystemEnumeratorIntegrationTests.cs)
**12 real-world scenarios:**

1. **Typical C# Project** - Find source files, exclude build artifacts
2. **Configuration Files** - Multi-level appsettings discovery
3. **Documentation** - Multiple file type matching
4. **Test Files** - Include tests, exclude generated code
5. **Monorepo** - Target specific workspace
6. **Script Files** - Various extensions (.sh, .ps1, .sql)
7. **Modified Configs** - Exclude defaults
8. **Large Directory** - Streaming performance (1000 files)
9. **Gitignore Style** - Multiple common exclusions
10. **Versioned Files** - Pattern-based version matching
11. **Nested Exclusions** - Complex directory filtering
12. **Multiple Enumerations** - Consistency verification

### Security Tests (FileSystemEnumeratorSecurityTests.cs)
**30+ security-focused tests:**

#### Path Injection Prevention
- ✅ Unix absolute paths (`/etc/passwd`, `/var/log`)
- ✅ Windows absolute paths (`C:\Windows`, `D:\Data`)
- ✅ UNC paths (`\\network\share`)
- ✅ Parent directory traversal (`../../../`)

#### Base Directory Enforcement
- ✅ Results never escape base directory
- ✅ Path normalization

#### Special File Handling
- ✅ Symbolic links
- ✅ Null bytes in patterns

#### Access Control
- ✅ UnauthorizedAccessException handling
- ✅ Graceful directory access failures

#### Input Validation
- ✅ Whitespace-only rejection
- ✅ Mixed valid/invalid pattern handling

#### Concurrency
- ✅ Thread-safe multiple enumerators
- ✅ Parallel enumeration consistency

#### Error Recovery
- ✅ Directory deletion during enumeration
- ✅ DirectoryNotFoundException handling

## Running Tests

### Run All Tests
```bash
dotnet test
```

### Run by Category
```bash
# Unit tests only
dotnet test --filter "Category=Unit"

# Security tests only
dotnet test --filter "Category=Security"

# Integration tests only
dotnet test --filter "Category=Integration"
```

### Run with Coverage
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### Run with Detailed Output
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Run Specific Test
```bash
dotnet test --filter "FullyQualifiedName~EnumerateFiles_WithDoubleStarWildcard"
```

## Test Fixtures

### TemporaryFileSystemFixture
Provides utilities for creating temporary file system structures for testing:

- **`CreateTempDirectory()`** - Creates empty temp directory
- **`CreateTempDirectory(Dictionary<string, string>)`** - Creates directory with specified files
- **`CreateStandardTestStructure()`** - Creates realistic project structure

Automatic cleanup on disposal ensures no leftover test files.

## Coverage Goals

Based on project guidelines in CLAUDE.md:
- ✅ **Minimum**: 70% overall coverage
- ✅ **Target**: 80%+ for business logic
- ✅ **Critical**: 100% for security validation

Current coverage focuses on:
- All public API surface
- All security validation paths
- All glob pattern combinations
- All error handling paths

## Test Naming Convention

Tests follow the pattern: `MethodName_Scenario_ExpectedResult`

Examples:
- `Constructor_WithValidAbsolutePath_ShouldSucceed`
- `EnumerateFiles_WithDoubleStarWildcard_ShouldMatchRecursively`
- `AddIncludePattern_WithAbsolutePath_ShouldThrowArgumentException`

## Key Test Principles

1. **Isolation** - Each test is independent
2. **Speed** - Unit tests run in milliseconds
3. **Clarity** - Test names and code express intent
4. **AAA Pattern** - Arrange, Act, Assert structure
5. **Edge Cases** - Comprehensive boundary testing
6. **Security First** - Extensive validation testing

## Continuous Integration

All tests:
- ✅ Run on every commit/PR
- ✅ Must pass for build to succeed
- ✅ Generate coverage reports
- ✅ Run in clean environment

## Adding New Tests

When adding functionality to `FileSystemEnumerator`:

1. Add unit tests to `FileSystemEnumeratorTests.cs`
2. Add integration scenario to `FileSystemEnumeratorIntegrationTests.cs`
3. If security-related, add to `FileSystemEnumeratorSecurityTests.cs`
4. Follow existing naming conventions
5. Use `TemporaryFileSystemFixture` for test data
6. Ensure tests are fast and isolated

## Dependencies

- **xUnit** 2.9.3 - Test framework
- **FluentAssertions** 7.0.0 - Readable assertions
- **Microsoft.NET.Test.Sdk** 17.14.1 - Test SDK
- **coverlet.collector** 6.0.4 - Coverage collection

All versions centrally managed in `Directory.Packages.props`.
