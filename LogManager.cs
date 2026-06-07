using System;
using System.IO;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace KaplatEx3_Server
{
    public static class LogManager
    {
        public static LoggingLevelSwitch RequestLevelSwitch { get; } = new LoggingLevelSwitch(LogEventLevel.Information);
        public static LoggingLevelSwitch BooksLevelSwitch { get; } = new LoggingLevelSwitch(LogEventLevel.Information);

        public static Serilog.ILogger RequestLogger { get; private set; }
        public static Serilog.ILogger BooksLogger { get; private set; }

        private static int _requestCounter = 0;

        public static void Initialize()
        {
            string logsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(logsDirectory))
            {
                Directory.CreateDirectory(logsDirectory);
            }

            string requestLogFile = Path.Combine(logsDirectory, "requests.log");
            string booksLogFile = Path.Combine(logsDirectory, "books.log");

            RequestLogger = new LoggerConfiguration()
            .MinimumLevel.ControlledBy(RequestLevelSwitch)
            .WriteTo.File(requestLogFile, outputTemplate: "{Message}{NewLine}")
            .WriteTo.Console(outputTemplate: "{Message}{NewLine}")
            .CreateLogger();

            BooksLogger = new LoggerConfiguration()
            .MinimumLevel.ControlledBy(BooksLevelSwitch)
            .WriteTo.File(booksLogFile, outputTemplate: "{Message}{NewLine}")
            .CreateLogger();
        }
        
        public static int IncrementRequestCounter()
        {
            return System.Threading.Interlocked.Increment(ref _requestCounter);
        }

        public static string FormatLogLine(string level, string message, int requestNum)
        {
            string timestamp = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss.fff");
            return $"{timestamp} {level.ToUpper()}: {message} | request #{requestNum}";
    }
    }
}
