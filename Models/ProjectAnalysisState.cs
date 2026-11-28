using System.Collections.Generic;

namespace CKJMAnalyzer.Models;

  /// <summary>
  /// Represents the mutable state of an ongoing project analysis run.
  /// This holds the metrics, class observations, and aggregated results 
  /// specific to a single project execution.
  /// </summary>
  public class ProjectAnalysisState
  {
      /// <summary>
      /// Gets the dictionary mapping class names to their observed raw metrics and analysis data.
      /// </summary>
      public Dictionary<string, MetricData> ClassNameToMetricData { get; } = new();

      /// <summary>
      /// Gets the list of concrete class names identified in Spring XML bean configurations.
      /// </summary>
      public List<string> XmlConcreteClasses { get; } = new();

      /// <summary>
      /// Gets the list of interfaces mapped to the concrete bean classes.
      /// </summary>
      public List<string> XmlInterfaces { get; } = new();

      /// <summary>
      /// Gets the list of all unique class names discovered during analysis.
      /// </summary>
      public List<string> ClassNames { get; } = new();

      /// <summary>
      /// Gets the dictionary containing aggregated metrics for the project.
      /// </summary>
      public Dictionary<string, Metric> MetricTotals { get; } = new();

      /// <summary>
      /// Initializes a new instance of the <see cref="ProjectAnalysisState"/> class.
      /// </summary>
      public ProjectAnalysisState()
      {
          Reset();
      }

      /// <summary>
      /// Clears all collections and re-initializes metric accumulators.
      /// </summary>
      public void Reset()
      {
          ClassNameToMetricData.Clear();
          XmlConcreteClasses.Clear();
          XmlInterfaces.Clear();
          ClassNames.Clear();
          MetricTotals.Clear();
          
          MetricTotals["CA"] = new Metric("CA");
          MetricTotals["CE"] = new Metric("CE");
          MetricTotals["DCE"] = new Metric("DCE");
          MetricTotals["CBO"] = new Metric("CBO");
          MetricTotals["LOC"] = new Metric("LOC");
          MetricTotals["DCBO"] = new Metric("DCBO");
          MetricTotals["LCOM"] = new Metric("LCOM");
          MetricTotals["RFC"] = new Metric("RFC");
          MetricTotals["DI_PARAMS"] = new Metric("DI_PARAMS");
      }

      /// <summary>
      /// Aggregates metrics from an individual class analysis into the project-wide totals.
      /// </summary>
      /// <param name="data">The <see cref="MetricData"/> obtained for a specific class.</param>
      public void AccumulateMetrics(MetricData data)
      {
          MetricTotals["CA"].Add(data.MetricNameValue["CA"]);
          MetricTotals["CE"].Add(data.MetricNameValue["CE"]);
          MetricTotals["DCE"].Add(data.DCe);
          MetricTotals["CBO"].Add(data.MetricNameValue["CBO"]);
          MetricTotals["LOC"].Add(data.MetricNameValue["LOC"]);
          MetricTotals["DCBO"].Add(data.DCbo);
          MetricTotals["LCOM"].Add(data.MetricNameValue["LCOM"]);
          MetricTotals["RFC"].Add(data.MetricNameValue["RFC"]);
          MetricTotals["DI_PARAMS"].Add(data.DIParamCount);
      }
  }
