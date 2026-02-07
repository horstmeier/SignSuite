namespace SignSuite.Enumerator.Tests.Fixtures;

/// <summary>
/// Fixture for creating and managing temporary file system structures for testing.
/// </summary>
public class TemporaryFileSystemFixture : IDisposable
{
    private readonly List<string> _tempDirectories = [];

    /// <summary>
    /// Creates a temporary directory with a specified file structure.
    /// </summary>
    /// <param name="structure">Dictionary mapping relative file paths to their content.</param>
    /// <returns>The absolute path to the created temporary directory.</returns>
    public string CreateTempDirectory(Dictionary<string, string>? structure = null)
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"SignSuiteTest_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempDir);
        _tempDirectories.Add(tempDir);

        if (structure != null)
        {
            foreach (var (relativePath, content) in structure)
            {
                var fullPath = Path.Combine(tempDir, relativePath);
                var directory = Path.GetDirectoryName(fullPath);

                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(fullPath, content);
            }
        }

        return tempDir;
    }

    /// <summary>
    /// Creates a standard test directory structure with various file types and subdirectories.
    /// </summary>
    public string CreateStandardTestStructure()
    {
        return CreateTempDirectory(new Dictionary<string, string>
        {
            // Root level files
            ["file1.txt"] = "content1",
            ["file2.cs"] = "class File2 {}",
            ["README.md"] = "# README",

            // Subdirectory with files
            ["src/Program.cs"] = "class Program {}",
            ["src/Helper.cs"] = "class Helper {}",
            ["src/Data.json"] = "{}",

            // Nested subdirectories
            ["src/Services/UserService.cs"] = "class UserService {}",
            ["src/Services/AuthService.cs"] = "class AuthService {}",
            ["src/Models/User.cs"] = "class User {}",

            // Build artifacts (to test exclusion)
            ["bin/Debug/output.dll"] = "binary",
            ["obj/Debug/temp.obj"] = "object",

            // Test files
            ["tests/UnitTests.cs"] = "class UnitTests {}",
            ["tests/Integration/IntegrationTests.cs"] = "class IntegrationTests {}",

            // Hidden files
            [".gitignore"] = "*.suo",
            ["src/.editorconfig"] = "root = true",

            // Various extensions
            ["docs/guide.pdf"] = "pdf content",
            ["images/logo.png"] = "png data",
            ["config.xml"] = "<config/>",
            ["package.json"] = "{}",
        });
    }

    public void Dispose()
    {
        foreach (var dir in _tempDirectories)
        {
            try
            {
                if (Directory.Exists(dir))
                {
                    Directory.Delete(dir, recursive: true);
                }
            }
            catch
            {
                // Best effort cleanup
            }
        }
    }
}
