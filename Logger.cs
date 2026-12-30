using System;
using System.IO;

namespace BxnnyLocke
{
    public static class Logger
    {
        private static readonly string LogPath = Path.Combine(AppContext.BaseDirectory, "bxnnylocke_log.txt");
        private static readonly object _lock = new object();

        public static void Log(string message)
        {
            try
            {
                lock (_lock)
                {
                    File.AppendAllText(LogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}{Environment.NewLine}");
                }
            }
            catch
            {
                // Si ni siquiera se puede escribir el log, no queremos que esto provoque otro error.
            }
        }

        public static void LogException(string context, Exception ex)
        {
            Log($"{context}: {ex}");
        }
    }
}
