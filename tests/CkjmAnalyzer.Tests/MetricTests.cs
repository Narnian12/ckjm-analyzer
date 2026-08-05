using CKJMAnalyzer.Models;
using Xunit;

namespace CkjmAnalyzer.Tests;

public class MetricTests
{
   [Fact]
   public void Add_accumulates_values_and_mean_returns_average()
   {
      var metric = new Metric("CE");

      metric.Add(4);
      metric.Add(6);

      Assert.Equal(10, metric.Accumulator);
      Assert.Equal(2, metric.Count);
      Assert.Equal(5, metric.ComputeMean());
   }

   [Fact]
   public void Empty_metric_mean_is_nan_until_empty_metric_behavior_is_defined()
   {
      var metric = new Metric("CE");

      Assert.True(double.IsNaN(metric.ComputeMean()));
   }
}
