using System.IO.Enumeration;
using System.Security.Principal;

namespace WinPurge.Core;

public readonly record struct DirectoryStats(long Bytes, int Files);

public static class FileSystemHelper
{
    public static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    public static string ExpandEnv(string path) => Environment.ExpandEnvironmentVariables(path);

    private static EnumerationOptions CreateOptions(bool recursive) => new()
    {
        RecurseSubdirectories = recursive,
        IgnoreInaccessible = true,
        ReturnSpecialDirectories = false,
        AttributesToSkip = FileAttributes.ReparsePoint
    };

    private static FileSystemEnumerable<T> Enumerate<T>(
        string root, string pattern, bool recursive, bool directories, FileSystemEnumerable<T>.FindTransform transform)
    {
        var matchAll = pattern == "*";
        return new FileSystemEnumerable<T>(root, transform, CreateOptions(recursive))
        {
            ShouldIncludePredicate = (ref FileSystemEntry entry) =>
                entry.IsDirectory == directories &&
                (directories || matchAll || FileSystemName.MatchesSimpleExpression(pattern, entry.FileName))
        };
    }

    public static DirectoryStats Measure(string path, string pattern = "*", bool recursive = true,
        CancellationToken ct = default)
    {
        long bytes = 0;
        var files = 0;

        try
        {
            if (File.Exists(path)) return new DirectoryStats(new FileInfo(path).Length, 1);
            if (!Directory.Exists(path)) return default;

            var lengths = Enumerate<long>(path, pattern, recursive, directories: false,
                static (ref FileSystemEntry entry) => entry.Length);

            foreach (var length in lengths)
            {
                bytes += length;
                files++;
                if ((files & 0x3FF) == 0) ct.ThrowIfCancellationRequested();
            }
        }
        catch (OperationCanceledException) { throw; }
        catch { }

        return new DirectoryStats(bytes, files);
    }

    public static long GetSize(string path, string searchPattern = "*", bool recursive = true) =>
        Measure(path, searchPattern, recursive).Bytes;

    public static CategoryCleanResult ClearDirectoryContents(
        string path, string searchPattern = "*", bool recursive = true, bool removeEmptySubfolders = true,
        CancellationToken ct = default)
    {
        var result = new CategoryCleanResult();
        if (!Directory.Exists(path)) return result;

        List<string> files;
        try
        {
            files = Enumerate<string>(path, searchPattern, recursive, directories: false,
                static (ref FileSystemEntry entry) => entry.ToFullPath()).ToList();
        }
        catch { files = new List<string>(); }

        foreach (var file in files)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var info = new FileInfo(file);
                var size = info.Length;
                if (info.IsReadOnly) info.IsReadOnly = false;

                info.Delete();
                result.FreedBytes += size;
                result.DeletedCount++;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                result.SkippedCount++;
            }
        }

        if (recursive && removeEmptySubfolders)
            RemoveEmptyDirectories(path, ct);

        return result;
    }

    private static void RemoveEmptyDirectories(string root, CancellationToken ct)
    {
        List<string> directories;
        try
        {
            directories = Enumerate<string>(root, "*", recursive: true, directories: true,
                static (ref FileSystemEntry entry) => entry.ToFullPath())
                .OrderByDescending(d => d.Length)
                .ToList();
        }
        catch { return; }

        foreach (var directory in directories)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                if (!Directory.EnumerateFileSystemEntries(directory).Any())
                    Directory.Delete(directory);
            }
            catch { }
        }
    }
}
