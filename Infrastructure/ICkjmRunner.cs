namespace CKJMAnalyzer.Infrastructure;

  /// <summary>
  /// Defines an interface for executing the CKJM analysis tool.
  /// </summary>
  public interface ICkjmRunner
  {
      /// <summary>
      /// Executes the CKJM analysis for a given project.
      /// </summary>
      /// <param name="projectPath">The root directory of the project to analyze.</param>
      /// <param name="sourceFiles">A list of files (e.g., .class or .jar) to be analyzed.</param>
      /// <param name="ct">A token to monitor for cancellation requests.</param>
      /// <returns>An array of lines representing the raw CKJM output.</returns>
      Task<string[]> RunAsync(string projectPath, List<string> sourceFiles, CancellationToken ct);
  }
