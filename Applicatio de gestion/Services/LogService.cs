namespace Applicatio_de_gestion.Services
{
    /// <summary>
    /// Service de logs qui écrit dans un fichier ET dans Debug
    /// </summary>
    public static class LogService
    {
        private static readonly object _lock = new object();
        private static string? _logFilePath;

        static LogService()
        {
            try
            {
                var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                _logFilePath = Path.Combine(appDataPath, "gestion_nsc1_logs.txt");
                
                // Nettoyer le fichier au démarrage
                File.WriteAllText(_logFilePath, $"=== Logs démarrés le {DateTime.Now} ===\n");
            }
            catch
            {
                _logFilePath = null;
            }
        }

        public static void Log(string message)
        {
            var logMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
            
            // Écrire dans Debug
            System.Diagnostics.Debug.WriteLine(logMessage);
            
            // Écrire dans Console
            Console.WriteLine(logMessage);
            
            // Écrire dans fichier
            if (_logFilePath != null)
            {
                try
                {
                    lock (_lock)
                    {
                        File.AppendAllText(_logFilePath, logMessage + "\n");
                    }
                }
                catch { }
            }
        }

        public static string GetLogFilePath() => _logFilePath ?? "Non disponible";

        public static string GetLogs()
        {
            if (_logFilePath != null && File.Exists(_logFilePath))
            {
                try
                {
                    return File.ReadAllText(_logFilePath);
                }
                catch { }
            }
            return "Aucun log disponible";
        }
    }
}
