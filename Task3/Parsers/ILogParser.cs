using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task3.Core;

namespace Task3.Parsers
{
    public interface ILogParser
    {
        bool CanParse(string logLine);
        LogEntry Parse(string logLine);
    }
}
