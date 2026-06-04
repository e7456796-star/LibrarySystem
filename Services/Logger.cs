using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace LibrarySystem.Services
{
    public static class Logger
    {
        private static string logFilePath;
        private static readonly object lockObj = new object();

        static Logger()
        {
            var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);

            logFilePath = Path.Combine(logDir, $"library_log_{DateTime.Now:yyyyMMdd}.txt");
        }

        public static void Initialize()
        {
            LogInfo("=== Логгер инициализирован ===");
        }

        public static void LogInfo(string message)
        {
            Log("INFO", message);
        }

        public static void LogWarning(string message)
        {
            Log("WARN", message);
            Debug.WriteLine($"[WARN] {message}");
        }

        public static void LogError(string message, Exception ex = null)
        {
            var errorMsg = message;
            if (ex != null)
            {
                errorMsg += $"\nException: {ex.Message}\nStack Trace: {ex.StackTrace}";
            }
            Log("ERROR", errorMsg);
            Trace.TraceError(errorMsg);
        }

        public static void LogDebug(string message)
        {
#if DEBUG
            Log("DEBUG", message);
            Debug.WriteLine($"[DEBUG] {DateTime.Now:HH:mm:ss.fff}: {message}");
#endif
        }

        private static void Log(string level, string message)
        {
            lock (lockObj)
            {
                try
                {
                    var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] [Thread:{Thread.CurrentThread.ManagedThreadId}] {message}";
                    File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
                }
                catch { }
            }
        }
    }
}