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
    public class Format2Parser : ILogParser
    {
        private static readonly Regex Pattern = new Regex(
            @"^(\d{4}-\d{2}-\d{2})\s+" +
            @"(\d{2}:\d{2}:\d{2}\.\d+)\|" +
            @"\s*(\w+)\|" +
            @"\d+\|" +
            @"([^|]+)\|" +
            @"\s*(.+)$",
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
            var method = match.Groups[4].Value.Trim();
            var message = match.Groups[5].Value;

            if (!DateTime.TryParseExact($"{dateStr} {timeStr}",
                LogConstants.DateFormats.INPUT_FORMAT2,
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
                Method = string.IsNullOrWhiteSpace(method) ? LogConstants.LogLevels.DEFAULT_METHOD : method,
                Message = message,
                IsValid = true,
                OriginalFormat = logLine
            };
        }
    }
}