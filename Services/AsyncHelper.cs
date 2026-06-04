using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibrarySystem.Services
{
    public static class AsyncHelper
    {
        public static void LogThreadInfo(string context)
        {
            Logger.LogDebug($"[{context}] Thread: {Thread.CurrentThread.ManagedThreadId}, " +
                $"IsThreadPool: {Thread.CurrentThread.IsThreadPoolThread}");
        }

        public static void SafeInvoke(Control control, Action action)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(action);
            }
            else
            {
                action();
            }
        }

        public static async Task<T> WithTimeout<T>(Task<T> task, int timeoutMs, string operationName)
        {
            if (await Task.WhenAny(task, Task.Delay(timeoutMs)) == task)
            {
                return await task;
            }
            else
            {
                Logger.LogWarning($"Timeout: {operationName} exceeded {timeoutMs} ms");
                throw new TimeoutException($"Операция {operationName} превысила таймаут {timeoutMs} мс");
            }
        }
    }
}