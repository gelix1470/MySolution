using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3.Core
{
    public class LogEntry
    {
        public DateTime OriginalDateTime { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsValid { get; set; }
        public string OriginalFormat { get; set; } = string.Empty;

        public string FormatDate() => OriginalDateTime.ToString("dd-MM-yyyy");
        public string FormatTime() => OriginalDateTime.ToString("HH:mm:ss.fff");

        public override string ToString()
        {
            return $"{FormatDate()}\t{FormatTime()}\t{Level}\t{Method}\t{Message}";
        }
    }
}
