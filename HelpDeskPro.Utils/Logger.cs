using System.IO;

namespace HelpDeskPro.Utils
{
    public static class Logger
    {
        // The logs file should stay in the same folder as the data JSONs
        private static string LogFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Application.log");

        public static void Log(string message, string type = "INFO")
        {
            try
            {
                // Guarantee the folder exists

                string directory = Path.GetDirectoryName(LogFile);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Formato: [DATA HORA] [TIPO] Mensagem
                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{type}] {message}{Environment.NewLine}";

                // O AppendAllText cria o ficheiro se não existir, ou adiciona ao fim se já existir
                File.AppendAllText(LogFile, logLine);
            }
            catch
            {
                // Theres nowhere to register this, so it'll be here so the program doesn't crash
            }
        }
    }
}