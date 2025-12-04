using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Task3.Core.LogConstants;
using Task3.Core;

namespace Task3.Parsers
{
    public class Format1Parser : ILogParser
    {
        private static readonly Regex Pattern = new Regex(
            @"^(\d{2}\.\d{2}\.\d{4})\s+" +
            @"(\d{2}:\d{2}:\d{2}\.\d+)\s+" +
            @"(\w+)\s+" +
            @"(.+)$",
            RegexOptions.Compiled);

        public bool CanParse(string logLine)
        {
            return Pattern.IsMatch(logLine);
        }

        public LogEntry Parse(string logLine)
        {
            var match = Pattern.Match(logLine);
            if (!match.Success)
                throw new FormatException($"Неправильный формат: {logLine}");

            var dateStr = match.Groups[1].Value;
            var timeStr = match.Groups[2].Value;
            var level = match.Groups[3].Value;
            var message = match.Groups[4].Value;

            if (!DateTime.TryParseExact($"{dateStr} {timeStr}",
                LogConstants.DateFormats.INPUT_FORMAT1,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dateTime))
            {
                throw new FormatException($"Неправильный формат времени: {dateStr} {timeStr}");
            }

            return new LogEntry
            {
                OriginalDateTime = dateTime,
                Level = LogConstants.LogLevels.Normalize(level),
                Method = LogConstants.LogLevels.DEFAULT_METHOD,
                Message = message,
                IsValid = true,
                OriginalFormat = logLine
            };
        }
    }
}