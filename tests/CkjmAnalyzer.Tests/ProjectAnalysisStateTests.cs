using CKJMAnalyzer.Models;
using Xunit;

namespace CkjmAnalyzer.Tests;

public class ProjectAnalysisStateTests
{
    [Fact]
    public void AccumulateMetrics_correctly_aggregates_values()
    {
        var state = new ProjectAnalysisState();
        var data1 = new MetricData { DCe = 2, DIParamCount = 1 };
        data1.MetricNameValue["CA"] = 10;
        data1.MetricNameValue["CE"] = 5;
        data1.MetricNameValue["CBO"] = 15;
        data1.MetricNameValue["LOC"] = 100;
        data1.MetricNameValue["LCOM"] = 0;
        data1.MetricNameValue["RFC"] = 20;

        var data2 = new MetricData { DCe = 3, DIParamCount = 2 };
        data2.MetricNameValue["CA"] = 5;
        data2.MetricNameValue["CE"] = 5;
        data2.MetricNameValue["CBO"] = 10;
        data2.MetricNameValue["LOC"] = 50;
        data2.MetricNameValue["LCOM"] = 0;
        data2.MetricNameValue["RFC"] = 10;

        state.AccumulateMetrics(data1);
        state.AccumulateMetrics(data2);

        Assert.Equal(15, state.MetricTotals["CA"].Accumulator);
        Assert.Equal(10, state.MetricTotals["CE"].Accumulator);
        Assert.Equal(3, state.MetricTotals["DI_PARAMS"].Accumulator);
        Assert.Equal(5, state.MetricTotals["DCE"].Accumulator);
    }

    [Fact]
    public void Reset_clears_all_metrics()
    {
        var state = new ProjectAnalysisState();
        state.MetricTotals["CA"].Add(10);
        
        state.Reset();
        
        Assert.Equal(0, state.MetricTotals["CA"].Accumulator);
        Assert.Empty(state.ClassNameToMetricData);
        Assert.Empty(state.ClassNames);
    }
}
