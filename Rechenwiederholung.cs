using System;

namespace Konsolenrechner2
{
    /// <summary>
    /// Klasse zur Verwaltung und Wiederholung der letzten Berechnung
    /// </summary>
    public static class Rechenwiederholung
    {
        /// <summary>
        /// Zeigt die letzte Berechnung an und fragt, ob sie wiederholt werden soll.
        /// </summary>
        /// <param name="historyManager">Die HistoryManager-Instanz zum Zugriff auf die Historie.</param>
        /// <returns>Den letzten Historieneintrag oder null, wenn keine vorhanden ist.</returns>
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