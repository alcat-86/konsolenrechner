using System;
using System.Collections.Generic;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Verwaltet die Rechenhistorie der Anwendung.
    /// </summary>
    /// <remarks>
    /// Die Historie wird sowohl im Speicher als auch in einer Datei unter
    /// %APPDATA%\Konsolenrechner2\history.txt gespeichert. Beim Erstellen
    /// des <see cref="HistoryManager"/> wird die vorhandene Datei geladen.
    /// Schreibzugriffe an die Datei erfolgen append-weise.
    /// </remarks>
    public class HistoryManager
    {
        private readonly string historyFile;
        private readonly List<string> history = new List<string>();

        /// <summary>
        /// Initialisiert eine neue Instanz des <see cref="HistoryManager"/>.
        /// </summary>
        /// <remarks>
        /// Legt das Verzeichnis im Benutzer-Application-Data-Ordner an und
        /// lädt gegebenenfalls vorhandene Einträge aus der Datei in den
        /// internen Speicher.
        /// </remarks>
        public HistoryManager()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dir = Path.Combine(appData, "Konsolenrechner2");

            try
            {
                Directory.CreateDirectory(dir);
                historyFile = Path.Combine(dir, "history.txt");

                LadeHistory();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Datei-/Verzeichniszugriffsfehler beim Initialisieren der Historie.
                // Historie im Speicher bleibt leer, Programm soll weiterlaufen.
                Console.WriteLine($"Warnung: Historie konnte nicht initialisiert werden: {ex.Message}");
                Logger.Default.Add($"Fehler beim Initialisieren des HistoryManager: {ex}");
                historyFile = Path.Combine(dir, "history.txt");
            }
        }

        /// <summary>
        /// Lädt die vorhandene Rechenhistorie aus der Datei in das interne Speicher-Listfeld.
        /// </summary>
        /// <remarks>
        /// Wenn die Datei nicht existiert, wird nichts unternommen. Vorhandene Zeilen der
        /// Datei werden unverändert in die Liste übernommen. Diese Methode wird beim
        /// Erstellen des <see cref="HistoryManager"/> aufgerufen, um den internen Zustand zu initialisieren.
        /// </remarks>
        private void LadeHistory()
        {
            try
            {
                if (File.Exists(historyFile))
                {
                    history.AddRange(File.ReadAllLines(historyFile));
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine($"Warnung: Rechenhistorie konnte nicht geladen werden: {ex.Message}");
                Logger.Default.Add($"Fehler beim Laden der Rechenhistorie: {ex}");
                // Falls Laden fehlschlägt, einfach mit leerer Historie weitermachen
            }
        }

        /// <summary>
        /// Fügt einen Eintrag zur Historie hinzu und schreibt ihn in die Datei.
        /// </summary>
        /// <param name="eintrag">Der hinzuzufügende Historieneintrag (z. B. "2 + 2 = 4").</param>
        /// <remarks>
        /// Der Eintrag wird zuerst in den internen Speicher übernommen und
        /// anschließend am Ende der Datei angehängt. Bei Dateizugriffsfehlern
        /// wird die Meldung geloggt, das Programm aber nicht beendet.
        /// </remarks>
        public void Add(string eintrag)
        {
            if (eintrag == null) throw new ArgumentNullException(nameof(eintrag));

            // Zuerst in den Speicher übernehmen, damit die Historie auch bei Schreibfehlern konsistent bleibt
            history.Add(eintrag);

            try
            {
                File.AppendAllText(historyFile, eintrag + Environment.NewLine);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Schreibfehler protokollieren, aber nicht werfen — Historie im Speicher bleibt erhalten
                Console.WriteLine($"Fehler beim Schreiben der Rechenhistorie in die Datei: {ex.Message}");
                Logger.Default.Add($"Fehler beim Schreiben der Rechenhistorie in die Datei: {ex}");
            }
        }

        /// <summary>
        /// Gibt die gesamte Rechenhistorie auf der Konsole aus.
        /// </summary>
        /// <remarks>
        /// Wenn keine Einträge vorhanden sind, wird eine entsprechende Meldung
        /// ausgegeben.
        /// </remarks>
        public void Anzeigen()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("Keine Rechenhistorie vorhanden.");
                return;
            }

            Console.WriteLine("------------ Rechenhistorie ------------");
            foreach (var eintrag in history)
            {
                Console.WriteLine(eintrag);
            }
            Console.WriteLine("---------------------------------------");
        }

        /// <summary>
        /// Löscht die gespeicherte Historie im Speicher und/oder in der Datei.
        /// </summary>
        /// <param name="inMemory">Wenn <c>true</c>, wird die interne Liste geleert.</param>
        /// <param name="inFile">Wenn <c>true</c>, wird die Datei aus dem Dateisystem gelöscht.</param>
        /// <remarks>
        /// Beide Operationen sind unabhängig voneinander. Beim Löschen der Datei
        /// wird vorab geprüft, ob die Datei überhaupt existiert.
        /// </remarks>
        public void Loeschen(bool inMemory = true, bool inFile = true)
        {
            if (inMemory) history.Clear();

            if (inFile)
            {
                try
                {
                    if (File.Exists(historyFile)) File.Delete(historyFile);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Console.WriteLine($"Fehler beim Löschen der Historie-Datei: {ex.Message}");
                    Logger.Default.Add($"Fehler beim Löschen der Historie-Datei: {ex}");
                }
            }
        }

        /// <summary>
        /// Prüft, ob die Historie keine Einträge enthält.
        /// </summary>
        /// <returns><c>true</c>, wenn keine Einträge vorhanden sind; sonst <c>false</c>.</returns>
        public bool IstLeer() => history.Count == 0;

        /// <summary>
        /// Gibt den letzten Eintrag aus der Historie zurück.
        /// </summary>
        /// <returns>Den letzten Historieneintrag oder <c>null</c>, wenn keine Einträge vorhanden sind.</returns>
        public string? GetLetzterEintrag()
        {
            if (history.Count == 0) return null;
            return history[history.Count - 1];
        }
    }
}
