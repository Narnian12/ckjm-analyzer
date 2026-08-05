using CKJMAnalyzer.Models;
using Xunit;

namespace CkjmAnalyzer.Tests;

public class MetricDataTests
{
   [Fact]
   public void ConsumeMetrics_maps_ckjm_values_to_named_metrics()
   {
      var data = new MetricData();
      var values = Enumerable.Range(1, 18).Select(value => value.ToString()).ToList();

      data.ConsumeMetrics(values);

      Assert.Equal(1, data.MetricNameValue["WMC_NOM"]);
      Assert.Equal(4, data.MetricNameValue["CBO"]);
      Assert.Equal(7, data.MetricNameValue["CA"]);
      Assert.Equal(8, data.MetricNameValue["CE"]);
      Assert.Equal(11, data.MetricNameValue["LOC"]);
      Assert.Equal(18, data.MetricNameValue["AMC"]);
      Assert.Equal(18, data.MetricNameValue.Count);
   }

   [Fact]
   public void AnalyzeDependencyInjection_counts_parameter_and_xml_dependencies_once()
   {
      var data = new MetricData
      {
         ParameterTypes = ["service.PaymentService", "service.PaymentService", "java.lang.String"],
         EfferentCouplings = ["org.springframework.beans.Bean", "api.PaymentApi"],
         MetricNameValue = new Dictionary<string, double>
         {
            ["CA"] = 3,
            ["CE"] = 4
         }
      };

      data.AnalyzeDependencyInjection(
         ["service.PaymentService", "service.OrderService"],
         ["api.PaymentApi"]);

      Assert.Equal(2, data.DIParamCount);
      Assert.Equal(2, data.DCe);
      Assert.Equal(5, data.DCbo);
   }

   [Fact]
   public void AnalyzeDependencyInjection_does_not_use_xml_dependencies_without_spring_coupling()
   {
      var data = new MetricData
      {
         EfferentCouplings = ["api.PaymentApi"],
         MetricNameValue = new Dictionary<string, double>
         {
            ["CA"] = 2,
            ["CE"] = 1
         }
      };

      data.AnalyzeDependencyInjection([], ["api.PaymentApi"]);

      Assert.Equal(0, data.DIParamCount);
      Assert.Equal(1, data.DCe);
      Assert.Equal(3, data.DCbo);
   }
}
