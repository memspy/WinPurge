using System.Diagnostics;
using System.Text;

namespace WinPurge.Core;

public static class PowerShellRunner
{
    public static Task<(int ExitCode, string StdOut, string StdErr)> RunAsync(string script, CancellationToken ct = default) =>
        RunProcessAsync("powershell.exe",
            $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -Command \"{script.Replace("\"", "\\\"")}\"", ct);

    public static Task<(int ExitCode, string StdOut, string StdErr)> RunEncodedAsync(string script, CancellationToken ct = default)
    {
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        return RunProcessAsync("powershell.exe",
            $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand {encoded}", ct, Encoding.UTF8);
    }

    public static async Task<(int ExitCode, string StdOut, string StdErr)> RunProcessAsync(
        string fileName, string arguments, CancellationToken ct = default, Encoding? outputEncoding = null)
    {
        var psi = new ProcessStartInfo(fileName, arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        if (outputEncoding != null)
        {
            psi.StandardOutputEncoding = outputEncoding;
            psi.StandardErrorEncoding = outputEncoding;
        }

        using var proc = Process.Start(psi);
        if (proc == null) return (-1, string.Empty, "Process.Start returned null");

        var stdOutTask = proc.StandardOutput.ReadToEndAsync(ct);
        var stdErrTask = proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);

        return (proc.ExitCode, await stdOutTask, await stdErrTask);
    }
}
