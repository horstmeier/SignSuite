using DotNet.Globbing;

namespace SignSuite.Enumerator;

/// <summary>
/// Enumerates files in a directory using glob patterns with support for include and exclude filters.
/// Files are yielded as soon as they are found (streaming) rather than collecting all results first.
/// </summary>
public class FileSystemEnumerator
{
    private readonly string _baseDirectory;
    private readonly List<Glob> _includePatterns = [];
    private readonly List<Glob> _excludePatterns = [];

    /// <summary>
    /// Creates a new FileSystemEnumerator with the specified base directory.
    /// </summary>
    /// <param name="baseDirectory">The base directory for all glob patterns. Must be an absolute path.</param>
    /// <exception cref="ArgumentException">Thrown when baseDirectory is null, empty, or not an absolute path.</exception>
    /// <exception cref="DirectoryNotFoundException">Thrown when the base directory does not exist.</exception>
    public FileSystemEnumerator(string baseDirectory)
    {
        if (string.IsNullOrWhiteSpace(baseDirectory))
        {
            throw new ArgumentException("Base directory cannot be null or empty.", nameof(baseDirectory));
        }

        if (!Path.IsPathFullyQualified(baseDirectory))
        {
            throw new ArgumentException("Base directory must be an absolute path.", nameof(baseDirectory));
        }

        if (!Directory.Exists(baseDirectory))
        {
            throw new DirectoryNotFoundException($"Base directory does not exist: {baseDirectory}");
        }

        _baseDirectory = Path.GetFullPath(baseDirectory);
    }

    /// <summary>
    /// Adds an include pattern. Only files matching at least one include pattern will be returned.
    /// </summary>
    /// <param name="pattern">The glob pattern (must be relative).</param>
    /// <exception cref="ArgumentException">Thrown when pattern is absolute or invalid.</exception>
    public void AddIncludePattern(string pattern)
    {
        ValidatePattern(pattern);
        _includePatterns.Add(Glob.Parse(pattern));
    }

    /// <summary>
    /// Adds multiple include patterns.
    /// </summary>
    /// <param name="patterns">The glob patterns (must be relative).</param>
    public void AddIncludePatterns(IEnumerable<string> patterns)
    {
        foreach (var pattern in patterns)
        {
            AddIncludePattern(pattern);
        }
    }

    /// <summary>
    /// Adds an exclude pattern. Files matching any exclude pattern will be filtered out.
    /// </summary>
    /// <param name="pattern">The glob pattern (must be relative).</param>
    /// <exception cref="ArgumentException">Thrown when pattern is absolute or invalid.</exception>
    public void AddExcludePattern(string pattern)
    {
        ValidatePattern(pattern);
        _excludePatterns.Add(Glob.Parse(pattern));
    }

    /// <summary>
    /// Adds multiple exclude patterns.
    /// </summary>
    /// <param name="patterns">The glob patterns (must be relative).</param>
    public void AddExcludePatterns(IEnumerable<string> patterns)
    {
        foreach (var pattern in patterns)
        {
            AddExcludePattern(pattern);
        }
    }

    /// <summary>
    /// Enumerates files matching the include patterns while excluding files matching exclude patterns.
    /// Files are yielded as soon as they are found for streaming scenarios.
    /// </summary>
    /// <returns>An enumerable of absolute file paths.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no include patterns have been specified.</exception>
    public IEnumerable<string> EnumerateFiles()
    {
        if (_includePatterns.Count == 0)
        {
            throw new InvalidOperationException("At least one include pattern must be specified.");
        }

        // Recursively enumerate all files in the base directory
        foreach (var filePath in EnumerateFilesRecursive(_baseDirectory))
        {
            // Get the relative path from the base directory
            var relativePath = Path.GetRelativePath(_baseDirectory, filePath);

            // Normalize path separators to forward slashes for glob matching
            var normalizedPath = relativePath.Replace(Path.DirectorySeparatorChar, '/');

            // Check if file matches any exclude pattern
            if (_excludePatterns.Any(pattern => pattern.IsMatch(normalizedPath)))
            {
                continue;
            }

            // Check if file matches any include pattern
            if (_includePatterns.Any(pattern => pattern.IsMatch(normalizedPath)))
            {
                yield return filePath;
            }
        }
    }

    /// <summary>
    /// Validates that a pattern is relative and not an absolute path.
    /// </summary>
    private static void ValidatePattern(string pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            throw new ArgumentException("Pattern cannot be null or empty.", nameof(pattern));
        }

        // Check for absolute path indicators (security check)
        if (Path.IsPathFullyQualified(pattern) ||
            pattern.StartsWith('/') ||
            pattern.StartsWith('\\') ||
            (pattern.Length >= 2 && pattern[1] == ':')) // Windows drive letter
        {
            throw new ArgumentException($"Pattern must be relative, not absolute: {pattern}", nameof(pattern));
        }

        // Check for parent directory traversal at the start (security check)
        if (pattern.StartsWith("../") || pattern.StartsWith("..\\"))
        {
            throw new ArgumentException($"Pattern cannot start with parent directory traversal: {pattern}", nameof(pattern));
        }
    }

    /// <summary>
    /// Recursively enumerates all files in a directory and its subdirectories.
    /// </summary>
    private static IEnumerable<string> EnumerateFilesRecursive(string directory)
    {
        // Enumerate files in current directory
        IEnumerable<string> files;
        try
        {
            files = Directory.EnumerateFiles(directory);
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories we don't have access to
            yield break;
        }
        catch (DirectoryNotFoundException)
        {
            // Skip directories that were deleted during enumeration
            yield break;
        }

        foreach (var file in files)
        {
            yield return file;
        }

        // Recursively enumerate subdirectories
        IEnumerable<string> directories;
        try
        {
            directories = Directory.EnumerateDirectories(directory);
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories we don't have access to
            yield break;
        }
        catch (DirectoryNotFoundException)
        {
            // Skip directories that were deleted during enumeration
            yield break;
        }

        foreach (var subDirectory in directories)
        {
            foreach (var file in EnumerateFilesRecursive(subDirectory))
            {
                yield return file;
            }
        }
    }
}