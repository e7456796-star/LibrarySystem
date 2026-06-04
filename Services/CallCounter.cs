using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace LibrarySystem.Services
{
    public static class CallCounter
    {
        private static Dictionary<string, int> callCounts = new Dictionary<string, int>();
        private static object lockObj = new object();

        [Conditional("DEBUG")]
        public static void Increment(string methodName)
        {
            lock (lockObj)
            {
                if (!callCounts.ContainsKey(methodName))
                    callCounts[methodName] = 0;
                callCounts[methodName]++;
            }
        }

        [Conditional("DEBUG")]
        public static void Report()
        {
            Debug.WriteLine("=== СТАТИСТИКА ВЫЗОВОВ ===");
            foreach (var kvp in callCounts.OrderByDescending(x => x.Value))
            {
                Debug.WriteLine($"{kvp.Key}: {kvp.Value} calls");
            }
        }
    }
}