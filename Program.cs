using System.Diagnostics;
using System.Globalization;
using System.Text;
using CommandLine;
using System.Xml.Linq;
using CKJMAnalyzer.Models;
using CKJMAnalyzer.Infrastructure;

namespace CKJMAnalyzer;

class Program
{
   static async Task Main(string[] args)
   {
      var options = default(CKJMAnalyzerOptions);
      Parser.Default.ParseArguments<CKJMAnalyzerOptions>(args)
         .WithParsed(parsedOptions =>
         {
            options = parsedOptions;
         });

      if (string.IsNullOrWhiteSpace(options?.Extension))
      {
         Console.WriteLine("Error: Must define an extension using -e and a valid extension, such as `class` or `jar`");
         return;
      }

      var fileExtension = "*." + options?.Extension;
      var runner = new CkjmRunner();

      Console.WriteLine("CKJM Analyzer begin...");

      var projects = Directory.EnumerateDirectories(Path.Combine(Environment.CurrentDirectory, "projects")).ToList();
      int totalProjects = projects.Count;
      int currentProject = 1;

      var csv = new StringBuilder();
      csv.AppendLine("Project,DI,LOC,CBO,NCBO,DCBO,NDCBO,CA,CE,DCE");

      foreach (var project in projects)
      {
         Console.WriteLine($"Analyzing project {currentProject++} of {totalProjects}");
         
         var state = new ProjectAnalysisState();
         var projectPath = project;

         // Accumulate Java beans XML DI
         var xmlFiles = Directory.EnumerateFiles(projectPath, "*.xml", SearchOption.AllDirectories).ToList();
         foreach (var xmlFile in xmlFiles)
         {
            var xml = XElement.Load(xmlFile);
            foreach (var descendant in xml.Descendants())
            {
               if (descendant.Name.ToString().Contains("bean"))
               {
                  foreach (var attr in descendant.Attributes())
                  {
                     if (attr.Name.LocalName.ToLower().Equals("class"))
                     {
                        state.XmlConcreteClasses.Add(attr.Value);
                     }
                  }
               }
            }
         }

         var sourceFiles = Directory.EnumerateFiles(projectPath, fileExtension, SearchOption.AllDirectories).ToList();
         var ckjm_output = await runner.RunAsync(projectPath, sourceFiles, CancellationToken.None);

         foreach (var output_line in ckjm_output)
         {
            var line = output_line.Split(" ").ToList();
            if (line.First() == "ckjm-analyzer")
            {
               line.RemoveAt(0);
               var className = line.First();
               if (!state.ClassNameToMetricData.ContainsKey(className))
               {
                  state.ClassNameToMetricData[className] = new MetricData();
                  state.ClassNames.Add(className);
               }
               line.RemoveAt(0);
               var analysisType = line.First();
               line.RemoveAt(0);
               if (line.Count() == 0) continue;

               switch (analysisType)
               {
                  case "parameter_types": state.ClassNameToMetricData[className].ParameterTypes.AddRange(line); break;
                  case "interfaces": state.ClassNameToMetricData[className].Interface = line.First(); break;
                  case "efferent_couplings": state.ClassNameToMetricData[className].EfferentCouplings.AddRange(line); break;
                  case "metrics": state.ClassNameToMetricData[className].ConsumeMetrics(line); break;
               }
            }
         }

         foreach (var xmlConcreteClass in state.XmlConcreteClasses)
         {
            if (state.ClassNameToMetricData.ContainsKey(xmlConcreteClass))
            {
               state.XmlInterfaces.Add(state.ClassNameToMetricData[xmlConcreteClass].Interface);
            }
         }

         foreach (var metricData in state.ClassNameToMetricData.Values)
         {
            if (metricData.MetricNameValue.Count == 0) continue;
            metricData.AnalyzeDependencyInjection(state.ClassNames, state.XmlInterfaces);
            state.AccumulateMetrics(metricData);
         }

         var diProportion = state.MetricTotals["CE"].Accumulator == 0 ? 0 : state.MetricTotals["DI_PARAMS"].Accumulator / state.MetricTotals["CE"].Accumulator;
         var totalCBO = state.MetricTotals["CA"].ComputeMean() + state.MetricTotals["CE"].ComputeMean();
         var normalizedCBO = 1 - (1 / (1 + totalCBO));
         var normalizedDCBO = 1 - (1 / (1 + state.MetricTotals["DCBO"].ComputeMean()));

         var newLine = $"{Path.GetFileName(project)},{diProportion.ToString(CultureInfo.InvariantCulture)},{state.MetricTotals["LOC"].Accumulator.ToString(CultureInfo.InvariantCulture)},{totalCBO.ToString(CultureInfo.InvariantCulture)},{normalizedCBO.ToString(CultureInfo.InvariantCulture)},{state.MetricTotals["DCBO"].ComputeMean().ToString(CultureInfo.InvariantCulture)},{normalizedDCBO.ToString(CultureInfo.InvariantCulture)},{state.MetricTotals["CA"].ComputeMean().ToString(CultureInfo.InvariantCulture)},{state.MetricTotals["CE"].ComputeMean().ToString(CultureInfo.InvariantCulture)},{state.MetricTotals["DCE"].ComputeMean().ToString(CultureInfo.InvariantCulture)}";
         csv.AppendLine(newLine);
      }
      await File.WriteAllTextAsync("metric_output.csv", csv.ToString());
   }
}