using FluentAssertions;
using SignSuite.Enumerator.Tests.Fixtures;

namespace SignSuite.Enumerator.Tests.Unit;

[Trait("Category", "Unit")]
public class FileSystemEnumeratorTests : IClassFixture<TemporaryFileSystemFixture>
{
    private readonly TemporaryFileSystemFixture _fixture;

    public FileSystemEnumeratorTests(TemporaryFileSystemFixture fixture)
    {
        _fixture = fixture;
    }

    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidAbsolutePath_ShouldSucceed()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();

        // Act
        var enumerator = new FileSystemEnumerator(tempDir);

        // Assert
        enumerator.Should().NotBeNull();
    }

    [Fact]
    public void Constructor_WithNullPath_ShouldThrowArgumentException()
    {
        // Act
        var act = () => new FileSystemEnumerator(null!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be null or empty*")
            .And.ParamName.Should().Be("baseDirectory");
    }

    [Fact]
    public void Constructor_WithEmptyPath_ShouldThrowArgumentException()
    {
        // Act
        var act = () => new FileSystemEnumerator("");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be null or empty*")
            .And.ParamName.Should().Be("baseDirectory");
    }

    [Fact]
    public void Constructor_WithWhitespacePath_ShouldThrowArgumentException()
    {
        // Act
        var act = () => new FileSystemEnumerator("   ");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be null or empty*")
            .And.ParamName.Should().Be("baseDirectory");
    }

    [Fact]
    public void Constructor_WithRelativePath_ShouldThrowArgumentException()
    {
        // Act
        var act = () => new FileSystemEnumerator("relative/path");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*must be an absolute path*")
            .And.ParamName.Should().Be("baseDirectory");
    }

    [Fact]
    public void Constructor_WithNonExistentDirectory_ShouldThrowDirectoryNotFoundException()
    {
        // Arrange
        var nonExistentPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        // Act
        var act = () => new FileSystemEnumerator(nonExistentPath);

        // Assert
        act.Should().Throw<DirectoryNotFoundException>()
            .WithMessage($"*{nonExistentPath}*");
    }

    #endregion

    #region Pattern Validation Tests

    [Fact]
    public void AddIncludePattern_WithValidRelativePattern_ShouldSucceed()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddIncludePattern("**/*.cs");

        // Assert
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("/absolute/path/*.cs")]
    [InlineData("C:\\absolute\\path\\*.cs")]
    [InlineData("\\absolute\\path")]
    public void AddIncludePattern_WithAbsolutePath_ShouldThrowArgumentException(string pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddIncludePattern(pattern);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*must be relative, not absolute*");
    }

    [Theory]
    [InlineData("../../../etc/passwd")]
    [InlineData("..\\..\\Windows\\System32")]
    public void AddIncludePattern_WithParentDirectoryTraversal_ShouldThrowArgumentException(string pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddIncludePattern(pattern);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot start with parent directory traversal*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddIncludePattern_WithNullOrEmpty_ShouldThrowArgumentException(string? pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddIncludePattern(pattern!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be null or empty*");
    }

    [Fact]
    public void AddExcludePattern_WithValidRelativePattern_ShouldSucceed()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddExcludePattern("**/bin/**");

        // Assert
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("/absolute/path/*.cs")]
    [InlineData("C:\\absolute\\path\\*.cs")]
    public void AddExcludePattern_WithAbsolutePath_ShouldThrowArgumentException(string pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddExcludePattern(pattern);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*must be relative, not absolute*");
    }

    #endregion

    #region Basic Enumeration Tests

    [Fact]
    public void EnumerateFiles_WithoutIncludePattern_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.EnumerateFiles().ToList();

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*At least one include pattern*");
    }

    [Fact]
    public void EnumerateFiles_WithSingleIncludePattern_ShouldReturnMatchingFiles()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().NotBeEmpty();
        files.Should().OnlyContain(f => f.EndsWith(".cs"));
        files.Should().Contain(f => f.Contains("Program.cs"));
        files.Should().Contain(f => f.Contains("Helper.cs"));
    }

    [Fact]
    public void EnumerateFiles_WithMultipleIncludePatterns_ShouldReturnAllMatches()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePatterns(new[] { "**/*.cs", "**/*.json" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().Contain(f => f.EndsWith(".cs"));
        files.Should().Contain(f => f.EndsWith(".json"));
    }

    [Fact]
    public void EnumerateFiles_WithExcludePattern_ShouldFilterOutMatches()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");
        enumerator.AddExcludePattern("**/tests/**");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().NotContain(f => f.Contains("tests"));
        files.Should().Contain(f => f.Contains("src"));
    }

    [Fact]
    public void EnumerateFiles_WithMultipleExcludePatterns_ShouldFilterOutAllMatches()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*");
        enumerator.AddExcludePatterns(new[] { "**/bin/**", "**/obj/**" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().NotContain(f => f.Contains("bin"));
        files.Should().NotContain(f => f.Contains("obj"));
    }

    #endregion

    #region Glob Pattern Tests

    [Fact]
    public void EnumerateFiles_WithStarWildcard_ShouldMatchAnyCharacters()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["file.txt"] = "",
            ["another.txt"] = "",
            ["test.cs"] = ""
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(2);
        files.Should().OnlyContain(f => f.EndsWith(".txt"));
    }

    [Fact]
    public void EnumerateFiles_WithQuestionWildcard_ShouldMatchSingleCharacter()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["file1.txt"] = "",
            ["file2.txt"] = "",
            ["file10.txt"] = "",
            ["fileA.txt"] = ""
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("file?.txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(3); // file1, file2, fileA (not file10)
        files.Should().NotContain(f => f.Contains("file10"));
    }

    [Fact]
    public void EnumerateFiles_WithCharacterSet_ShouldMatchSpecifiedCharacters()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["fileA.txt"] = "",
            ["fileB.txt"] = "",
            ["fileC.txt"] = "",
            ["fileD.txt"] = ""
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("file[ABC].txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(3);
        files.Should().NotContain(f => f.Contains("fileD"));
    }

    [Fact]
    public void EnumerateFiles_WithCharacterRange_ShouldMatchRange()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["log0.txt"] = "",
            ["log5.txt"] = "",
            ["log9.txt"] = "",
            ["logA.txt"] = ""
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("log[0-9].txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(3);
        files.Should().NotContain(f => f.Contains("logA"));
    }

    [Fact]
    public void EnumerateFiles_WithNegatedCharacterSet_ShouldExcludeSpecifiedCharacters()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["fileA.txt"] = "",
            ["fileB.txt"] = "",
            ["fileX.txt"] = "",
            ["fileY.txt"] = ""
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("file[!AB].txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(2);
        files.Should().Contain(f => f.Contains("fileX"));
        files.Should().Contain(f => f.Contains("fileY"));
    }

    [Fact]
    public void EnumerateFiles_WithDoubleStarWildcard_ShouldMatchRecursively()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().Contain(f => f.Contains(Path.Combine("src", "Program.cs")));
        files.Should().Contain(f => f.Contains(Path.Combine("src", "Services", "UserService.cs")));
        files.Should().Contain(f => f.Contains(Path.Combine("src", "Models", "User.cs")));
    }

    [Fact]
    public void EnumerateFiles_WithSpecificSubdirectory_ShouldMatchOnlyInThatDirectory()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("src/**/*.cs");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().Contain(f => f.Contains(Path.Combine("src", "Program.cs")));
        files.Should().NotContain(f => f.Contains(Path.Combine("tests", "UnitTests.cs")));
    }

    #endregion

    #region Complex Pattern Tests

    [Fact]
    public void EnumerateFiles_WithComplexIncludeAndExclude_ShouldApplyBothCorrectly()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");
        enumerator.AddExcludePatterns(new[] { "**/bin/**", "**/obj/**", "**/tests/**" });

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().NotBeEmpty();
        files.Should().OnlyContain(f => f.EndsWith(".cs"));
        files.Should().NotContain(f => f.Contains("bin"));
        files.Should().NotContain(f => f.Contains("obj"));
        files.Should().NotContain(f => f.Contains("tests"));
        files.Should().Contain(f => f.Contains("src"));
    }

    [Fact]
    public void EnumerateFiles_WithOverlappingPatterns_ExcludeShouldTakePrecedence()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");
        enumerator.AddExcludePattern("**/User*.cs");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().Contain(f => f.Contains("Program.cs"));
        files.Should().NotContain(f => f.Contains("UserService.cs"));
        files.Should().NotContain(f => f.Contains("User.cs"));
    }

    #endregion

    #region Streaming Behavior Tests

    [Fact]
    public void EnumerateFiles_ShouldYieldResultsImmediately()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");

        var yieldedFiles = new List<string>();

        // Act - consume only first result
        foreach (var file in enumerator.EnumerateFiles())
        {
            yieldedFiles.Add(file);
            break; // Only take first file
        }

        // Assert - we should get at least one file without enumerating all
        yieldedFiles.Should().HaveCount(1);
    }

    [Fact]
    public void EnumerateFiles_CanBeEnumeratedMultipleTimes()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.cs");

        // Act
        var firstRun = enumerator.EnumerateFiles().ToList();
        var secondRun = enumerator.EnumerateFiles().ToList();

        // Assert
        firstRun.Should().BeEquivalentTo(secondRun);
    }

    #endregion

    #region Edge Cases and Error Handling

    [Fact]
    public void EnumerateFiles_WithEmptyDirectory_ShouldReturnEmptyResult()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().BeEmpty();
    }

    [Fact]
    public void EnumerateFiles_WithNoMatchingFiles_ShouldReturnEmptyResult()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.nonexistent");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().BeEmpty();
    }

    [Fact]
    public void EnumerateFiles_WithHiddenFiles_ShouldIncludeThem()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern(".*");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().Contain(f => f.Contains(".gitignore"));
    }

    [Fact]
    public void EnumerateFiles_ReturnsAbsolutePaths()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().OnlyContain(f => Path.IsPathFullyQualified(f));
    }

    [Fact]
    public void EnumerateFiles_WithDeepNesting_ShouldHandleCorrectly()
    {
        // Arrange
        var structure = new Dictionary<string, string>();
        var deepPath = "a/b/c/d/e/f/g/h/i/j/deep.txt";
        structure[deepPath] = "content";

        var tempDir = _fixture.CreateTempDirectory(structure);
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().ContainSingle();
        files.First().Should().EndWith("deep.txt");
    }

    #endregion

    #region Special Characters Tests

    [Fact]
    public void EnumerateFiles_WithSpacesInFileName_ShouldMatch()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["file with spaces.txt"] = "content",
            ["another file.txt"] = "content"
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(2);
        files.Should().Contain(f => f.Contains("file with spaces.txt"));
    }

    [Fact]
    public void EnumerateFiles_WithSpecialCharactersInPattern_ShouldEscape()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["file[1].txt"] = "content",
            ["file[2].txt"] = "content",
            ["file1.txt"] = "content"
        });
        var enumerator = new FileSystemEnumerator(tempDir);
        // Using double brackets to escape the literal bracket
        enumerator.AddIncludePattern("file[[]*].txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().HaveCount(2);
        files.Should().Contain(f => f.Contains("file[1].txt"));
        files.Should().Contain(f => f.Contains("file[2].txt"));
    }

    #endregion
}
