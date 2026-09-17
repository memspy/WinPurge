using System.Security.Principal;

namespace WinPurge.Core;

public static class FileSystemHelper
{
    public static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    public static string ExpandEnv(string path) => Environment.ExpandEnvironmentVariables(path);

    public static IEnumerable<string> SafeEnumerateFiles(string root, string searchPattern = "*")
    {
        if (!Directory.Exists(root)) yield break;

        var pending = new Stack<string>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            var dir = pending.Pop();
            IEnumerable<string> files = Array.Empty<string>();
            IEnumerable<string> subDirs = Array.Empty<string>();

            try { files = Directory.EnumerateFiles(dir, searchPattern); } catch { }
            try { subDirs = Directory.EnumerateDirectories(dir); } catch { }

            foreach (var f in files) yield return f;
            foreach (var d in subDirs) pending.Push(d);
        }
    }

    private static IEnumerable<string> SafeTopLevelFiles(string dir, string pattern)
    {
        try { return Directory.EnumerateFiles(dir, pattern); }
        catch { return Array.Empty<string>(); }
    }

    public static long GetSize(string path, string searchPattern = "*", bool recursive = true)
    {
        try
        {
            if (File.Exists(path)) return new FileInfo(path).Length;
            if (!Directory.Exists(path)) return 0;

            var files = recursive ? SafeEnumerateFiles(path, searchPattern) : SafeTopLevelFiles(path, searchPattern);

            long total = 0;
            foreach (var f in files)
            {
                try { total += new FileInfo(f).Length; } catch { }
            }
            return total;
        }
        catch { return 0; }
    }

    public static CategoryCleanResult ClearDirectoryContents(
        string path, string searchPattern = "*", bool recursive = true, bool removeEmptySubfolders = true)
    {
        var result = new CategoryCleanResult();
        if (!Directory.Exists(path)) return result;

        var files = recursive ? SafeEnumerateFiles(path, searchPattern) : SafeTopLevelFiles(path, searchPattern);

        foreach (var file in files.ToList())
        {
            try
            {
                var size = new FileInfo(file).Length;
                var attrs = File.GetAttributes(file);
                if (attrs.HasFlag(FileAttributes.ReadOnly))
                    File.SetAttributes(file, attrs & ~FileAttributes.ReadOnly);

                File.Delete(file);
                result.FreedBytes += size;
                result.DeletedCount++;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                result.SkippedCount++;
            }
        }

        if (recursive && removeEmptySubfolders)
        {
            IEnumerable<string> dirs;
            try
            {
                dirs = Directory.EnumerateDirectories(path, "*", SearchOption.AllDirectories)
                    .OrderByDescending(d => d.Length)
                    .ToList();
            }
            catch { dirs = Array.Empty<string>(); }

            foreach (var dir in dirs)
            {
                try
                {
                    if (!Directory.EnumerateFileSystemEntries(dir).Any())
                        Directory.Delete(dir);
                }
                catch { }
            }
        }

        return result;
    }
}
