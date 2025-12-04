using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3.Core
{

    public static class LogConstants
    {
        public const string DEFAULT_OUTPUT_FILE = "standardized.log";
        public const string DEFAULT_PROBLEMS_FILE = "problems.txt";

        public static class DateFormats
        {
            public const string INPUT_FORMAT1 = "dd.MM.yyyy HH:mm:ss.FFFFFFF";
            public const string INPUT_FORMAT2 = "yyyy-MM-dd HH:mm:ss.FFFFFFF";
        }

        public static class LogLevels
        {
            public const string INFO = "INFO";
            public const string WARN = "WARN";
            public const string ERROR = "ERROR";
            public const string DEBUG = "DEBUG";
            public const string DEFAULT_METHOD = "DEFAULT";

            public static string Normalize(string level)
            {
                return level?.ToUpper() switch
                {
                    "INFORMATION" => INFO,
                    "WARNING" => WARN,
                    "INFO" => INFO,
                    "WARN" => WARN,
                    "ERROR" => ERROR,
                    "DEBUG" => DEBUG,
                    _ => "UNKNOWN"
                };
            }
        }
    }
}
