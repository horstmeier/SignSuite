namespace SignSuite.Enumerator;

/// <summary>
/// Example usage of the FileSystemEnumerator class.
/// </summary>
public static class FileSystemEnumeratorExample
{
    public static void BasicExample()
    {
        // Create enumerator with base directory
        var enumerator = new FileSystemEnumerator("/path/to/your/project");

        // Add include patterns - find all C# files
        enumerator.AddIncludePattern("**/*.cs");

        // Add exclude patterns - skip generated and obj/bin directories
        enumerator.AddExcludePattern("**/obj/**");
        enumerator.AddExcludePattern("**/bin/**");
        enumerator.AddExcludePattern("**/*.g.cs");

        // List files (results are streamed as they're found)
        foreach (var file in enumerator.EnumerateFiles())
        {
            Console.WriteLine(file);
        }
    }

    public static void MultipleIncludesExample()
    {
        var enumerator = new FileSystemEnumerator("/path/to/your/project");

        // Find multiple file types
        enumerator.AddIncludePatterns([
            "**/*.cs",      // C# files
            "**/*.csproj",  // Project files
            "**/*.json" // JSON files
        ]);

        // Exclude test files and build artifacts
        enumerator.AddExcludePatterns(new[]
        {
            "**/obj/**",
            "**/bin/**",
            "**/*Tests/**",
        });

        foreach (var file in enumerator.EnumerateFiles())
        {
            Console.WriteLine(file);
        }
    }

    public static void WildcardExample()
    {
        var enumerator = new FileSystemEnumerator("/path/to/your/project");

        // Match files with single character wildcard
        enumerator.AddIncludePattern("File?.txt");      // Matches File1.txt, FileA.txt, etc.

        // Match files with character ranges
        enumerator.AddIncludePattern("Log[0-9].txt");   // Matches Log0.txt through Log9.txt

        // Match files with character sets
        enumerator.AddIncludePattern("Report[ABC].pdf"); // Matches ReportA.pdf, ReportB.pdf, ReportC.pdf

        // Exclude with negation
        enumerator.AddExcludePattern("*[!0-9].txt");    // Exclude files NOT ending with a digit

        foreach (var file in enumerator.EnumerateFiles())
        {
            Console.WriteLine(file);
        }
    }

    public static void StreamingExample()
    {
        var enumerator = new FileSystemEnumerator("/path/to/large/directory");

        enumerator.AddIncludePattern("**/*.log");

        // Files are yielded immediately as found - no need to wait for full scan
        // This is especially useful for large directories
        foreach (var file in enumerator.EnumerateFiles())
        {
            // Process each file as soon as it's found
            ProcessFile(file);

            // Can even break early if you find what you're looking for
            if (SomeCondition(file))
            {
                break;
            }
        }
    }

    private static void ProcessFile(string file)
    {
        // Example processing
        Console.WriteLine($"Processing: {file}");
    }

    private static bool SomeCondition(string file)
    {
        // Example condition
        return file.Contains("important");
    }
}
