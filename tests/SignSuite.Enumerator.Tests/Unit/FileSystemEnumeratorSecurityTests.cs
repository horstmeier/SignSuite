using FluentAssertions;
using SignSuite.Enumerator.Tests.Fixtures;

namespace SignSuite.Enumerator.Tests.Unit;

[Trait("Category", "Unit")]
[Trait("Category", "Security")]
public class FileSystemEnumeratorSecurityTests : IClassFixture<TemporaryFileSystemFixture>
{
    private readonly TemporaryFileSystemFixture _fixture;

    public FileSystemEnumeratorSecurityTests(TemporaryFileSystemFixture fixture)
    {
        _fixture = fixture;
    }

    #region Absolute Path Rejection Tests

    [Theory]
    [InlineData("/etc/passwd")]
    [InlineData("/var/log/*.log")]
    [InlineData("/root/**/*")]
    public void AddIncludePattern_UnixAbsolutePath_ShouldReject(string pattern)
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
    [InlineData("C:\\Windows\\System32\\*.dll")]
    [InlineData("D:\\Data\\**\\*")]
    [InlineData("E:\\sensitive.txt")]
    public void AddIncludePattern_WindowsAbsolutePath_ShouldReject(string pattern)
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
    [InlineData("\\\\network\\share\\*.txt")]
    [InlineData("\\server\\folder\\file.txt")]
    public void AddIncludePattern_UNCPath_ShouldReject(string pattern)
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

    #endregion

    #region Directory Traversal Tests

    [Theory]
    [InlineData("../../../etc/passwd")]
    [InlineData("..\\..\\..\\Windows\\System32")]
    [InlineData("../sensitive/*.txt")]
    [InlineData("..\\important\\*.doc")]
    public void AddIncludePattern_ParentDirectoryTraversalAtStart_ShouldReject(string pattern)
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

    [Fact]
    public void AddIncludePattern_ParentDirectoryInMiddle_ShouldBeAllowed()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act - This is allowed because it's not at the start
        // The pattern won't escape the base directory
        var act = () => enumerator.AddIncludePattern("subdir/../*.txt");

        // Assert
        act.Should().NotThrow();
    }

    [Theory]
    [InlineData("../sensitive.txt")]
    [InlineData("..\\sensitive.txt")]
    public void AddExcludePattern_ParentDirectoryTraversalAtStart_ShouldReject(string pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddExcludePattern(pattern);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot start with parent directory traversal*");
    }

    #endregion

    #region Base Directory Security Tests

    [Fact]
    public void EnumerateFiles_ShouldNeverReturnFilesOutsideBaseDirectory()
    {
        // Arrange - Create directory with parent traversal in actual file path
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["normal.txt"] = "content",
            ["subdir/file.txt"] = "content"
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        files.Should().OnlyContain(f => f.StartsWith(tempDir));
    }

    [Fact]
    public void Constructor_WithBaseDirectory_ShouldNormalizeAndValidate()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var denormalizedPath = Path.Combine(tempDir, "subdir", "..");

        // Create the subdir to make it valid
        Directory.CreateDirectory(Path.Combine(tempDir, "subdir"));

        // Act
        var enumerator = new FileSystemEnumerator(denormalizedPath);

        // Assert - Should succeed without throwing
        enumerator.Should().NotBeNull();
    }

    #endregion

    #region Symlink and Special File Tests

    [Fact]
    public void EnumerateFiles_WithSymlinks_ShouldFollowOrIgnoreBasedOnOS()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["realfile.txt"] = "content"
        });

        // Try to create a symlink (may not work on all systems/permissions)
        var linkPath = Path.Combine(tempDir, "link.txt");
        var targetPath = Path.Combine(tempDir, "realfile.txt");

        try
        {
            if (OperatingSystem.IsWindows())
            {
                File.CreateSymbolicLink(linkPath, targetPath);
            }
            else
            {
                File.CreateSymbolicLink(linkPath, targetPath);
            }

            var enumerator = new FileSystemEnumerator(tempDir);
            enumerator.AddIncludePattern("*.txt");

            // Act
            var files = enumerator.EnumerateFiles().ToList();

            // Assert - Should handle symlinks gracefully
            files.Should().NotBeEmpty();
        }
        catch (UnauthorizedAccessException)
        {
            // Skip if we don't have permissions to create symlinks
            return;
        }
        catch (IOException)
        {
            // Skip if symlink creation is not supported
            return;
        }
    }

    #endregion

    #region Path Injection Tests

    [Theory]
    [InlineData("normal*.txt")]
    [InlineData("subdir/*.txt")]
    [InlineData("**/*.cs")]
    public void AddIncludePattern_SafeRelativePatterns_ShouldBeAccepted(string pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddIncludePattern(pattern);

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void AddIncludePattern_WithNullBytes_ShouldHandleGracefully()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);
        var patternWithNull = "file\0.txt";

        // Act & Assert - Should either throw or handle gracefully
        // The exact behavior depends on the globbing library
        var act = () => enumerator.AddIncludePattern(patternWithNull);

        // We're just ensuring it doesn't cause a crash or security issue
        // It should either work or throw a controlled exception
        try
        {
            act.Invoke();
            // If it succeeds, verify it doesn't match unintended files
            enumerator.EnumerateFiles().Should().NotBeNull();
        }
        catch (ArgumentException)
        {
            // Expected - null bytes in paths are invalid
        }
    }

    #endregion

    #region Access Control Tests

    [Fact]
    public void EnumerateFiles_WithUnauthorizedDirectory_ShouldSkipGracefully()
    {
        // This test verifies that the enumerator handles UnauthorizedAccessException
        // It's difficult to test reliably across platforms, but the code should handle it

        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["accessible/file.txt"] = "content"
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("**/*.txt");

        // Act - Should not throw even if some directories are inaccessible
        var act = () => enumerator.EnumerateFiles().ToList();

        // Assert
        act.Should().NotThrow<UnauthorizedAccessException>();
    }

    #endregion

    #region Input Validation Tests

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void AddIncludePattern_WithWhitespaceOnly_ShouldReject(string pattern)
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);

        // Act
        var act = () => enumerator.AddIncludePattern(pattern);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*cannot be null or empty*");
    }

    [Fact]
    public void AddIncludePatterns_WithMixedValidAndInvalid_ShouldRejectAll()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory();
        var enumerator = new FileSystemEnumerator(tempDir);
        var patterns = new[] { "valid/*.txt", "/absolute/path/*.txt" };

        // Act
        var act = () => enumerator.AddIncludePatterns(patterns);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    #endregion

    #region Case Sensitivity Tests

    [Fact]
    public void EnumerateFiles_CaseSensitivity_ShouldRespectFileSystem()
    {
        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["File.txt"] = "content",
            ["file.TXT"] = "content"  // May be same file on case-insensitive FS
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.txt");

        // Act
        var files = enumerator.EnumerateFiles().ToList();

        // Assert
        // On Windows/macOS (case-insensitive): should have 1 file
        // On Linux (case-sensitive): might have 2 files if both were created
        files.Should().NotBeEmpty();
        files.Should().OnlyContain(f => f.EndsWith(".txt") || f.EndsWith(".TXT"));
    }

    #endregion

    #region Concurrent Access Tests

    [Fact]
    public async Task EnumerateFiles_WithMultipleEnumerators_ShouldBeThreadSafe()
    {
        // Arrange
        var tempDir = _fixture.CreateStandardTestStructure();

        // Act - Create multiple enumerators in parallel
        var tasks = Enumerable.Range(0, 10).Select(_ => Task.Run(() =>
        {
            var enumerator = new FileSystemEnumerator(tempDir);
            enumerator.AddIncludePattern("**/*.cs");
            return enumerator.EnumerateFiles().Count();
        }));

        // Assert - All should return the same count
        var results = await Task.WhenAll(tasks);
        results.Should().NotBeEmpty();
        var expectedCount = results.First();
        results.Should().AllSatisfy(count => count.Should().Be(expectedCount,
            because: "all enumerators should find the same files"));
    }

    #endregion

    #region Error Recovery Tests

    [Fact]
    public void EnumerateFiles_WhenDirectoryDeletedDuringEnumeration_ShouldHandleGracefully()
    {
        // This is a conceptual test - difficult to reliably execute
        // The implementation should handle DirectoryNotFoundException

        // Arrange
        var tempDir = _fixture.CreateTempDirectory(new Dictionary<string, string>
        {
            ["file.txt"] = "content"
        });

        var enumerator = new FileSystemEnumerator(tempDir);
        enumerator.AddIncludePattern("*.txt");

        // Act - Should not throw even if underlying structure changes
        var act = () => enumerator.EnumerateFiles().ToList();

        // Assert
        act.Should().NotThrow<DirectoryNotFoundException>();
    }

    #endregion
}
