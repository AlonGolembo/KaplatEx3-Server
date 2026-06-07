using System;
using System.Diagnostics;

namespace KaplatEx3_Server
{
    public class Utils
    {
        public static List<Genre> ParseGenres(string genres)
        {
            List<Genre> parsedGenres = new List<Genre>();

            if (!string.IsNullOrEmpty(genres))
            {
                // Split by comma and remove any accidental whitespace
                string[] genreStrings = genres.Split(',', StringSplitOptions.TrimEntries);

                foreach (var gStr in genreStrings)
                {
                    // Try to convert the string to the Genre enum (case-sensitive by default)
                    if (Enum.TryParse<Genre>(gStr, out Genre genre))
                    {
                        parsedGenres.Add(genre);
                    }
                    else
                    {
                        return null;
                    }
                }
            }

            return parsedGenres;
        }

        public static void RequestInfoLog(string i_Endpoint, string i_Method, out Stopwatch o_Stopwatch, out int o_ReqNum)
        {
            o_ReqNum = LogManager.IncrementRequestCounter();
            o_Stopwatch = System.Diagnostics.Stopwatch.StartNew();
            string reqInfo = LogManager.FormatLogLine("INFO", $"Incoming request | #{o_ReqNum} | resource: /{i_Endpoint} | HTTP Verb {i_Method}", o_ReqNum);
            LogManager.RequestLogger.Information(reqInfo);
        }

        public static void RequestDebugLog(Stopwatch i_StopWatch, int i_ReqNum)
        {
            i_StopWatch.Stop();
            string reqDebug = LogManager.FormatLogLine("DEBUG", $"request #{i_ReqNum} duration: {i_StopWatch.ElapsedMilliseconds}ms", i_ReqNum);
            LogManager.RequestLogger.Debug(reqDebug);
        }
    }
}
