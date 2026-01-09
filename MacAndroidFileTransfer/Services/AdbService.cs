using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MacAndroidFileTransfer.Services;

public static class AdbService
{
    private static string AdbPath => OperatingSystem.IsWindows() ? "adb.exe" : "adb";

    public static async Task<string> RunCommandAsync(string arguments, CancellationToken ct = default)
    {
        var psi = new ProcessStartInfo
        {
            FileName = AdbPath,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = psi };
        process.Start();

        // Ограничиваем время выполнения (например, 10 секунд)
        var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(10));

        try
        {
            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync(cts.Token);
            string output = await outputTask;
            string error = await errorTask;

            if (process.ExitCode != 0)
                throw new InvalidOperationException($"ADB error ({process.ExitCode}): {error}");

            return output;
        }
        catch (OperationCanceledException)
        {
            process.Kill();
            throw new TimeoutException("ADB command timed out.");
        }
    }
}