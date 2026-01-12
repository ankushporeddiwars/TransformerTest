using System;
using System.IO;
using Transformer.Applications.Interfaces;

namespace Transformer.Infrastructure.Services
{
    public class FileLogger : ILogger
    {
        private readonly string _logPath;

        public FileLogger()
        {
            _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", $"Logs_{DateTime.Now:yyyyMMdd}.log");
            Directory.CreateDirectory(Path.GetDirectoryName(_logPath));
        }

        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        public void LogError(string message, Exception ex = null)
        {
            var errorMessage = ex != null ? $"{message} - Exception: {ex.Message}" : message;
            WriteLog("ERROR", errorMessage);
        }

        public void LogWarning(string message)
        {
            WriteLog("WARNING", message);
        }

        private void WriteLog(string level, string message)
        {
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
            File.AppendAllText(_logPath, logEntry + Environment.NewLine);
        }
    }
}