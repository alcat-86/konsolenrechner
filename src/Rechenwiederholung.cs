using System;

namespace Konsolenrechner2
{
    /// <summary>
    /// Statische Hilfsklasse zur Verwaltung und Wiederholung der letzten durchgeführten Berechnung.
    /// </summary>
    /// <remarks>
    /// Diese Klasse ermöglicht es Benutzern, schnell auf die zuletzt durchgeführte mathematische 
    /// Operation zuzugreifen und diese bei Bedarf zu wiederholen. Die Funktionalität ist eng 
    /// mit dem HistoryManager integriert und verwendet UIHelper für konsistente Benutzerinteraktionen.
    /// 
    /// Hauptzwecke:
    /// - Anzeige der letzten Berechnung aus der Historie
    /// - Benutzerfreundliche Wiederholungsabfrage  
    /// - Grundlage für zukünftige automatische Wiederholungslogik
    /// - Integration in das Mathemenü als Option 11
    /// 
    /// Implementiert am: November 2025
    /// Letzte Aktualisierung: November 2025 - Erweiterte Kommentierung
    /// </remarks>
    public static class Rechenwiederholung
    {
        /// <summary>
        /// Zeigt die letzte Berechnung aus der Historie an und fragt den Benutzer, 
        /// ob diese wiederholt werden soll.
        /// </summary>
        /// <param name="historyManager">
        /// Die HistoryManager-Instanz zum Zugriff auf die gespeicherte Rechenhistorie.
        /// Darf nicht null sein, andernfalls wird eine Fehlermeldung ausgegeben.
        /// </param>
        /// <returns>
        /// Den letzten Historieneintrag als String, wenn eine Berechnung vorhanden ist 
        /// und der Benutzer die Wiederholung bestätigt; andernfalls null.
        /// </returns>
        /// <remarks>
        /// Diese Methode führt folgende Schritte aus:
        /// 1. Validierung des HistoryManager-Parameters
        /// 2. Abruf des letzten Eintrags aus der Historie
        /// 3. Anzeige einer entsprechenden Meldung bei leerer Historie
        /// 4. Präsentation der letzten Berechnung an den Benutzer
        /// 5. Ja/Nein-Abfrage über UIHelper für Wiederholung
        /// 6. Rückgabe des Eintrags oder null basierend auf Benutzerentscheidung
        /// 
        /// Zukünftige Erweiterungen könnten beinhalten:
        /// - Automatisches Parsing und Ausführen der Berechnung
        /// - Unterstützung für komplexere Operationswiederholungen
        /// - Batch-Wiederholung mehrerer Berechnungen
        /// </remarks>
        public static string? WiederholeLetzteBerechnung(HistoryManager historyManager)
        {
            if (historyManager == null)
            {
                Console.WriteLine("Fehler: HistoryManager ist nicht verfügbar.");
                return null;
            }

            var letzterEintrag = historyManager.GetLetzterEintrag();
            
            if (letzterEintrag == null)
            {
                Console.WriteLine("Keine vorherige Berechnung vorhanden.");
                return null;
            }

            Console.WriteLine($"Letzte Berechnung: {letzterEintrag}");

            if (UIHelper.AskYesNo("Möchten Sie die letzte Berechnung wiederholen?"))
            {
                Console.WriteLine("Wiederholung wird in einer zukünftigen Version implementiert.");
                Console.WriteLine($"Sie können die Werte manuell eingeben: {letzterEintrag}");
                return letzterEintrag;
            }

            return null;
        }
    }
}