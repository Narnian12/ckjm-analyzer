using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace CKJMAnalyzer.Infrastructure;

  public class CkjmRunner : ICkjmRunner
  {
      private const string JarPath = "ckjm_analysis.bat"; // Keeping current filename for now

      public async Task<string[]> RunAsync(string projectPath, List<string> sourceFiles, CancellationToken ct)
      {
          // Use a unique file for this specific run to prevent collisions
          var tempFileName = Path.Combine(projectPath, "fileNames.txt");
          await File.WriteAllLinesAsync(tempFileName, sourceFiles, ct);

          var startInfo = new ProcessStartInfo
          {
              FileName = JarPath,
              UseShellExecute = false,
              CreateNoWindow = true,
              RedirectStandardOutput = true,
              RedirectStandardError = true,
              WorkingDirectory = Environment.CurrentDirectory
          };

          using var process = new Process { StartInfo = startInfo };
          
          process.Start();

          var output = await process.StandardOutput.ReadToEndAsync(ct);
          var error = await process.StandardError.ReadToEndAsync(ct);

          await process.WaitForExitAsync(ct);

          if (process.ExitCode != 0)
          {
              throw new Exception($"CKJM analysis failed with exit code {process.ExitCode}. Error: {error}");
          }

          return output.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
      }
  }
