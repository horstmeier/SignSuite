using FluentAssertions;
using SignSuite.Enumerator.Tests.Fixtures;

namespace SignSuite.Enumerator.Tests.Unit;

[Trait("Category", "Integration")]
public class FileSystemEnumeratorIntegrationTests : IClassFixture<TemporaryFileSystemFixture>
{
    private readonly TemporaryFileSystemFixture _fixture;

    public FileSystemEnumeratorIntegrationTests(TemporaryFileSystemFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void Scenario_TypicalCSharpProject_FindAllSourceFiles()
    {
        // Arrange - Create a typical .NET project structure
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["MyProject.csproj"] = "<Project Sdk=\"Microsoft.NET.Sdk\"/>",
            ["Program.cs"] = "class Program {}",
            ["Services/UserService.cs"] = "class UserService {}",
            ["Services/EmailService.cs"] = "class EmailService {}",
            ["Models/User.cs"] = "class User {}",
            ["Models/Email.cs"] = "class Email {}",
            ["bin/Debug/net10.0/MyProject.dll"] = "binary",
            ["obj/Debug/net10.0/MyProject.dll"] = "binary",
            ["obj/project.assets.json"] = "{}",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");
        enumerator.AddExcludePatterns(new[] { "**/bin/**", "**/obj/**" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(5);
        files.Should().Contain(f => f.EndsWith("Program.cs"));
        files.Should().Contain(f => f.Contains(Path.Combine("Services", "UserService.cs")));
        files.Should().Contain(f => f.Contains(Path.Combine("Models", "User.cs")));
        files.Should().NotContain(f => f.Contains("bin"));
        files.Should().NotContain(f => f.Contains("obj"));
    }

    [Fact]
    public void Scenario_FindConfigurationFiles_AcrossMultipleLevels()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["appsettings.json"] = "{}",
            ["appsettings.Development.json"] = "{}",
            ["appsettings.Production.json"] = "{}",
            ["src/API/appsettings.json"] = "{}",
            ["src/Worker/appsettings.json"] = "{}",
            ["tests/appsettings.Test.json"] = "{}",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/appsettings*.json");
        enumerator.AddExcludePattern("**/tests/**");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(5);
        files.Should().NotContain(f => f.Contains("tests"));
    }

    [Fact]
    public void Scenario_DocumentationFiles_MultipleExtensions()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["README.md"] = "# Project",
            ["docs/getting-started.md"] = "# Getting Started",
            ["docs/api/endpoints.md"] = "# Endpoints",
            ["docs/deployment.pdf"] = "pdf content",
            ["docs/images/diagram.png"] = "image",
            ["CHANGELOG.md"] = "# Changes",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePatterns(new[] { "**/*.md", "**/*.pdf" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(5);
        files.Should().Contain(f => f.EndsWith(".md") || f.EndsWith(".pdf"));
    }

    [Fact]
    public void Scenario_FindTestFiles_ButExcludeGenerated()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["tests/Unit/ServiceTests.cs"] = "class Tests {}",
            ["tests/Integration/ApiTests.cs"] = "class Tests {}",
            ["tests/Generated/AutoTests.g.cs"] = "generated",
            ["tests/obj/Debug/Tests.dll"] = "binary",
            ["src/Services/UserService.cs"] = "class Service {}",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("tests/**/*.cs");
        enumerator.AddExcludePatterns(new[] { "**/*.g.cs", "**/obj/**" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(2);
        files.Should().Contain(f => f.Contains("ServiceTests.cs"));
        files.Should().Contain(f => f.Contains("ApiTests.cs"));
        files.Should().NotContain(f => f.Contains("AutoTests.g.cs"));
        files.Should().NotContain(f => f.Contains("UserService.cs"));
    }

    [Fact]
    public void Scenario_MonorepoStructure_TargetSpecificWorkspace()
    {
        // Arrange - Monorepo with multiple workspaces
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["packages/frontend/package.json"] = "{}",
            ["packages/frontend/src/index.ts"] = "",
            ["packages/backend/package.json"] = "{}",
            ["packages/backend/src/main.cs"] = "",
            ["packages/shared/package.json"] = "{}",
            ["packages/shared/types.ts"] = "",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("packages/backend/**/*.cs");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().ContainSingle();
        files.Should().Contain(f => f.Contains(Path.Combine("packages", "backend", "src", "main.cs")));
    }

    [Fact]
    public void Scenario_FindAllScripts_VariousExtensions()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["build.sh"] = "#!/bin/bash",
            ["deploy.ps1"] = "# PowerShell",
            ["scripts/setup.sh"] = "#!/bin/bash",
            ["scripts/clean.ps1"] = "# PowerShell",
            ["scripts/migration.sql"] = "SELECT *",
            ["src/Program.cs"] = "class Program {}",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePatterns(new[] { "**/*.sh", "**/*.ps1", "**/*.sql" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(5);
        files.Should().NotContain(f => f.EndsWith(".cs"));
    }

    [Fact]
    public void Scenario_FindModifiedConfigFiles_ExcludeDefaults()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["web.config"] = "<config/>",
            ["web.default.config"] = "<config/>",
            ["app.config"] = "<config/>",
            ["app.default.config"] = "<config/>",
            ["custom.config"] = "<config/>",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.config");
        enumerator.AddExcludePattern("*.default.config");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(3);
        files.Should().NotContain(f => f.Contains("default"));
    }

    [Fact]
    public void Scenario_LargeDirectory_StreamingPerformance()
    {
        // Arrange - Create many files
        var structure = new Dictionary<string, string>();
        for (int i = 0; i < 1000; i++)
        {
            structure[$"file{i}.txt"] = $"content{i}";
        }

        var tempDir = _fixture.CreateTempDirectory(structure);
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.txt");

        // Act - Take only first 10 files (streaming should be fast)
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var files = enumerator.EnumerateFiles().Take(10).ToList();
        stopwatch.Stop();

        // Assert
        files.Should().HaveCount(10);
        // Should be very fast since we're not enumerating all 1000 files
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000);
    }

    [Fact]
    public void Scenario_GitignoreStyle_MultipleExclusions()
    {
        // Arrange - Simulating .gitignore patterns
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["src/Program.cs"] = "",
            ["src/Helper.cs"] = "",
            ["node_modules/package/index.js"] = "",
            ["bin/Debug/app.dll"] = "",
            ["obj/Debug/temp.obj"] = "",
            [".vs/config.json"] = "",
            ["packages/lib.dll"] = "",
            ["*.suo"] = "",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*");
        enumerator.AddExcludePatterns(new[]
        {
            "**/node_modules/**",
            "**/bin/**",
            "**/obj/**",
            "**/.vs/**",
            "**/packages/**",
            "*.suo"
        });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(2);
        files.Should().OnlyContain(f => f.EndsWith(".cs"));
    }

    [Fact]
    public void Scenario_FindSpecificVersionedFiles()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["v1/api.json"] = "{}",
            ["v2/api.json"] = "{}",
            ["v3/api.json"] = "{}",
            ["latest/api.json"] = "{}",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("v[0-9]/api.json");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(3);
        files.Should().NotContain(f => f.Contains("latest"));
    }

    [Fact]
    public void Scenario_ComplexNestedExclusions()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["src/Services/User/UserService.cs"] = "",
            ["src/Services/User/UserRepository.cs"] = "",
            ["src/Services/Email/EmailService.cs"] = "",
            ["tests/Services/User/UserServiceTests.cs"] = "",
            ["tests/Services/Email/EmailServiceTests.cs"] = "",
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/Services/**/*.cs");
        enumerator.AddExcludePattern("**/tests/**");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(3);
        files.Should().NotContain(f => f.Contains("tests"));
        files.Should().Contain(f => f.Contains("UserService.cs"));
    }

    [Fact]
    public void Scenario_EnumerateMultipleTimes_SameResults()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");
        enumerator.AddExcludePatterns(new[] { "**/bin/**", "**/obj/**" });

        // Act - Enumerate multiple times
        var firstRun = enumerator.EnumerateFiles().ToList();
        var secondRun = enumerator.EnumerateFiles().ToList();
        var thirdRun = enumerator.EnumerateFiles().ToList();

        // Assert
        firstRun.Should().BeEquivalentTo(secondRun);
        firstRun.Should().BeEquivalentTo(thirdRun);
    }
}
