using System.Diagnostics;

namespace OllamaManager;

public class OllamaClient : IDisposable
{
    public async Task<List<OllamaModel>> GetRunningModelsAsync()
    {
        var models = new List<OllamaModel>();
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "ollama",
                Arguments = "ps",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null) return models;

            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split([' '], StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    models.Add(new OllamaModel
                    {
                        Name = parts[0],
                        Model = parts[0],
                        Size = ParseSize(parts[2])
                    });
                }
            }
        }
        catch { }
        return models;
    }

    public async Task<bool> StopModelAsync(string modelName)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "ollama",
                Arguments = $"stop {modelName}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process = Process.Start(psi);
            if (process == null) return false;

            await process.WaitForExitAsync();
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    private static long ParseSize(string sizeStr)
    {
        sizeStr = sizeStr.ToUpper().Trim();
        if (sizeStr.EndsWith("GB")) return (long)(double.Parse(sizeStr.Replace("GB", "")) * 1024 * 1024 * 1024);
        if (sizeStr.EndsWith("MB")) return (long)(double.Parse(sizeStr.Replace("MB", "")) * 1024 * 1024);
        if (sizeStr.EndsWith("KB")) return (long)(double.Parse(sizeStr.Replace("KB", "")) * 1024);
        return 0;
    }

    public void Dispose() { }
}

public class OllamaModel
{
    public string Name { get; set; } = "";
    public string Model { get; set; } = "";
    public long Size { get; set; }
    public long Duration { get; set; }
}