using System;
using System.IO;
using System.Threading;
using Transformer.Applications.Interfaces;

namespace Transformer.Infrastructure.Services
{
    public class FileLogger : ILogger
    {
        private readonly string _logPath;
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        public FileLogger()
        {
            _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", $"Logs_{DateTime.Now:yyyyMMdd}.log");
            Directory.CreateDirectory(Path.GetDirectoryName(_logPath));
        }

        public void LogInfo(string message)    => WriteLog("INFO",    message);
        public void LogWarning(string message) => WriteLog("WARNING", message);
        public void LogDebug(string message)   => WriteLog("DEBUG",   message);

        public void LogError(string message, Exception ex = null)
        {
            var text = ex == null
                ? message
                : $"{message}{Environment.NewLine}  Exception : {ex.GetType().Name}: {ex.Message}{Environment.NewLine}  StackTrace: {ex.StackTrace}";

            if (ex?.InnerException != null)
                text += $"{Environment.NewLine}  InnerException: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}";

            WriteLog("ERROR", text);
        }

        private void WriteLog(string level, string message)
        {
            var entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level,-7}] [Thread:{Thread.CurrentThread.ManagedThreadId}] {message}";
            _lock.Wait();
            try { File.AppendAllText(_logPath, entry + Environment.NewLine); }
            finally { _lock.Release(); }
        }
    }
}
