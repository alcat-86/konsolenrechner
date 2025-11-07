using System;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Robuste und fehlertolerant Logger-Klasse für persistente Protokollierung von Anwendungsereignissen.
    /// </summary>
    /// <remarks>
    /// Diese Klasse implementiert eine sichere Logging-Infrastruktur für den Konsolenrechner, die
    /// niemals die Hauptanwendung zum Absturz bringen kann. Sie wurde nach dem "Fail-Safe"-Prinzip
    /// entwickelt und deaktiviert sich automatisch bei unüberwindlichen I/O-Problemen.
    /// 
    /// **Hauptmerkmale:**
    /// - Automatische Verzeichniserstellung im Benutzer-AppData-Ordner
    /// - Fail-Safe-Verhalten: Logging-Fehler crashen niemals das Programm
    /// - Strukturierte Log-Level (INFO, WARN, ERROR) für bessere Filterung
    /// - Zeitstempel-basierte Einträge für chronologische Nachverfolgung
    /// - Singleton-Pattern über Logger.Default für einfachen projektweiten Zugriff
    /// 
    /// **Datei-Management:**
    /// - Speicherort: %AppData%\Konsolenrechner2\log.txt
    /// - Append-basiertes Schreiben (Historie bleibt erhalten)
    /// - Automatische Stream-Verwaltung mit using-Pattern
    /// - Graceful Degradation bei Dateisystem-Problemen
    /// 
    /// **Integration im Projekt:**
    /// - Exception-Protokollierung in allen Menü-Klassen
    /// - Fehlerbehandlung in HistoryManager I/O-Operationen  
    /// - Debugging-Unterstützung für Entwickler
    /// - Produktive Fehlerdiagnose ohne Console-Zugriff
    /// 
    /// **Convenience-Methoden:**
    /// - Add(message, level): Vollständige Kontrolle über Log-Level
    /// - Info(message): Schneller Zugriff für Informations-Logs
    /// - Warn(message): Warnung über potentielle Probleme
    /// - Error(message): Kritische Fehler und Exceptions
    /// 
    /// **Design-Philosophie:**
    /// - "Logging darf niemals das Programm crashen" - alle I/O-Operationen sind try-catch-geschützt
    /// - Minimaler Overhead bei deaktiviertem Logging (null-Check)
    /// - Keine externen Abhängigkeiten - nutzt nur .NET Standard-Bibliotheken
    /// 
    /// Implementiert: Oktober 2025 - Zentrale Logging-Infrastruktur
    /// Erweitert: Oktober 2025 - Log-Level und Convenience-Methoden  
    /// Letzte Aktualisierung: November 2025 - Comprehensive Documentation
    /// </remarks>
    public class Logger
    {
        // Pfad zur Logdatei. Null bedeutet: Logging ist deaktiviert (z.B. wenn Verzeichnis nicht erstellt werden konnte).
        private readonly string? logFile;

        /// <summary>
        /// Globaler Default-Logger (Singleton für einfachen Zugriff aus beliebigen Klassen).
        /// </summary>
        public static Logger Default { get; } = new Logger();

        /// <summary>
        /// Einfache Log-Level für den Logger.
        /// </summary>
        public enum LogLevel
        {
            INFO,
            WARN,
            ERROR
        }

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
        /// Fügt eine Log-Zeile mit Zeitstempel und optionalem Level-Präfix in die Logdatei ein.
        /// Wenn Logging deaktiviert ist, passiert nichts.
        /// </summary>
        /// <param name="message">Die zu protokollierende Nachricht</param>
        /// <param name="level">Log-Level, standardmäßig <see cref="LogLevel.INFO"/>.</param>
        public void Add(string message, LogLevel level = LogLevel.INFO)
        {
            if (logFile == null) return; // kein Logging möglich

            try
            {
                using (StreamWriter sw = new StreamWriter(logFile, true))
                {
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] - {message}");
                }
            }
            catch
            {
                // Logging darf niemals das Programm crashen
            }
        }

        /// <summary>
        /// Convenience: Schreibe eine INFO-Nachricht.
        /// </summary>
        public void Info(string message) => Add(message, LogLevel.INFO);

        /// <summary>
        /// Convenience: Schreibe eine WARN-Nachricht.
        /// </summary>
        public void Warn(string message) => Add(message, LogLevel.WARN);

        /// <summary>
        /// Convenience: Schreibe eine ERROR-Nachricht.
        /// </summary>
        public void Error(string message) => Add(message, LogLevel.ERROR);
    }
}
