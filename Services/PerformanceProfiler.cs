using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace LibrarySystem.Services
{
    public class PerformanceProfiler : IDisposable
    {
        private Stopwatch stopwatch;
        private string operationName;
        private static Dictionary<string, List<long>> metrics = new Dictionary<string, List<long>>();

        public PerformanceProfiler(string operationName)
        {
            this.operationName = operationName;
            stopwatch = Stopwatch.StartNew();
            Logger.LogDebug($"Начало операции: {operationName}");
        }

        public void Dispose()
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;

            lock (metrics)
            {
                if (!metrics.ContainsKey(operationName))
                    metrics[operationName] = new List<long>();
                metrics[operationName].Add(elapsedMs);
            }

            Logger.LogDebug($"Операция '{operationName}' выполнена за {elapsedMs} мс");

            if (elapsedMs > 100)
            {
                Logger.LogWarning($"Медленная операция: {operationName} заняла {elapsedMs} мс");
            }
        }

        public static void PrintReport()
        {
            Debug.WriteLine("=== ПРОФИЛЬ ПРОИЗВОДИТЕЛЬНОСТИ ===");
            foreach (var kvp in metrics.OrderByDescending(x => x.Value.Average()))
            {
                Debug.WriteLine($"{kvp.Key}: Avg={kvp.Value.Average():F0}ms, Max={kvp.Value.Max()}ms, Calls={kvp.Value.Count}");
            }
        }
    }
}