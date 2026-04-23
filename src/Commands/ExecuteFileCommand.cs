using System.Diagnostics;
using System.IO;

namespace ConsoleRunner
{
    [Command(PackageIds.ExecuteFile)]
    internal sealed class ExecuteFileCommand : BaseCommand<ExecuteFileCommand>
    {
        protected override Task InitializeCompletedAsync()
        {
            Command.Supported = false;
            return base.InitializeCompletedAsync();
        }

        protected override async Task ExecuteAsync(OleMenuCmdEventArgs e)
        {
            SolutionItem item = await VS.Solutions.GetActiveItemAsync();
            string filePath = item?.FullPath;

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                await VS.MessageBox.ShowWarningAsync("Code Runner", "No file selected or file not found.");
                return;
            }

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            string workingDir = Path.GetDirectoryName(filePath);

            ProcessStartInfo psi = extension switch
            {
                ".cmd" or ".bat" => new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = $"/k \"{filePath}\"",
                    WorkingDirectory = workingDir,
                    UseShellExecute = true,
                },
                ".ps1" => new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoExit -ExecutionPolicy Bypass -File \"{filePath}\"",
                    WorkingDirectory = workingDir,
                    UseShellExecute = true,
                },
                ".exe" => new ProcessStartInfo
                {
                    FileName = filePath,
                    WorkingDirectory = workingDir,
                    UseShellExecute = true,
                },
                _ => null,
            };

            if (psi == null)
            {
                await VS.MessageBox.ShowWarningAsync("Code Runner", $"Unsupported file type: {extension}");
                return;
            }

            try
            {
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                await VS.MessageBox.ShowErrorAsync("Code Runner", $"Failed to execute file: {ex.Message}");
            }
        }
    }
}
