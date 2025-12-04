using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.Core;
using Task3.Parsers;

namespace Task3.Services
{

    public class LogParserFactory
    {
        private readonly List<ILogParser> _parsers;

        public LogParserFactory()
        {
            _parsers = new List<ILogParser>
        {
            new Format1Parser(),
            new Format2Parser()
        };
        }

        public LogEntry ParseLine(string logLine, out bool isSupportedFormat)
        {
            foreach (var parser in _parsers)
            {
                if (parser.CanParse(logLine))
                {
                    try
                    {
                        isSupportedFormat = true;
                        return parser.Parse(logLine);
                    }
                    catch (FormatException)
                    {
                        isSupportedFormat = true;
                        return new LogEntry
                        {
                            IsValid = false,
                            OriginalFormat = logLine
                        };
                    }
                }
            }

            isSupportedFormat = false;
            return new LogEntry
            {
                IsValid = false,
                OriginalFormat = logLine
            };
        }
    }
}
