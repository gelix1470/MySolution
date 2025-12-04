using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.Core;

namespace Task3.Services
{
    public class LogProcessor
    {
        public class ProcessingStats
        {
            public int TotalLines { get; set; }
            public int ProcessedCount { get; set; }
            public int ProblemsCount { get; set; }
        }

        public ProcessingStats ProcessFile(string inputFile, string outputFile, string problemsFile)
        {
            var stats = new ProcessingStats();
            var parserFactory = new LogParserFactory();

            if (File.Exists(outputFile)) File.Delete(outputFile);
            if (File.Exists(problemsFile)) File.Delete(problemsFile);

            using (var outputWriter = new StreamWriter(outputFile, append: true))
            using (var problemsWriter = new StreamWriter(problemsFile, append: true))
            {
                var lines = File.ReadLines(inputFile);

                foreach (var line in lines)
                {
                    stats.TotalLines++;

                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var entry = parserFactory.ParseLine(line, out bool isSupportedFormat);

                    if (entry.IsValid)
                    {
                        outputWriter.WriteLine(entry.ToString());
                        stats.ProcessedCount++;
                    }
                    else
                    {
                        problemsWriter.WriteLine(line);
                        stats.ProblemsCount++;
                    }
                }
            }

            return stats;
        }
    }

}
