using System;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Logger-Klasse zum Schreiben einfacher Log-Einträge in eine Datei im AppData-Ordner.
    /// Bei Fehlern beim Anlegen der Datei wird Logging deaktiviert (kein Exception-Throw).
    /// </summary>
    public class Logger
    {
        // Pfad zur Logdatei. Null bedeutet: Logging ist deaktiviert (z.B. wenn Verzeichnis nicht erstellt werden konnte).
        private readonly string? logFile;

        /// <summary>
        /// Globaler Default-Logger (Singleton für einfachen Zugriff aus beliebigen Klassen).
        /// </summary>
        public static Logger Default { get; } = new Logger();

        /// <summary>
        /// Initialisiert eine neue Instanz des <see cref="Logger"/>.
        /// Erzeugt das Verzeichnis "%AppData%\Konsolenrechner2" und legt dort "log.txt" an.
        /// Bei Fehlern wird <see cref="logFile"/> auf null gesetzt, sodass keine Logversuche erfolgen.
        /// </summary>
        public Logger()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dir = Path.Combine(appData, "Konsolenrechner2");

            try
            {
                Directory.CreateDirectory(dir);
                logFile = Path.Combine(dir, "log.txt");
            }
            catch
            {
                // Falls etwas schiefgeht, Logging deaktivieren (kein Exception-Throw)
                logFile = null;
            }
        }

        /// <summary>
        /// Fügt eine Log-Zeile mit Zeitstempel in die Logdatei ein.
        /// Wenn Logging deaktiviert ist, passiert nichts.
        /// </summary>
        /// <param name="message">Die zu protokollierende Nachricht</param>
        public void Add(string message)
        {
            if (logFile == null) return; // kein Logging möglich

            try
            {
                using (StreamWriter sw = new StreamWriter(logFile, true))
                {
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                }
            }
            catch
            {
                // Logging darf niemals das Programm crashen
            }
        }
    }
}
