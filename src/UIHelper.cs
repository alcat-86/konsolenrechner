using System;

namespace Konsolenrechner2
{
    /// <summary>
    /// Zentrale Hilfsklasse für häufig verwendete Konsolen-Interaktionen und Benutzerabfragen.
    /// </summary>
    /// <remarks>
    /// Diese statische Klasse standardisiert alle Ja/Nein-Abfragen im Konsolenrechner und sorgt 
    /// für eine konsistente Benutzererfahrung. Sie eliminiert Code-Duplikate und zentralisiert 
    /// die UI-Interaktionslogik.
    /// 
    /// Hauptfunktionen:
    /// - Einheitliche Ja/Nein-Abfragen mit standardisiertem Format
    /// - Spezielle Methoden für häufige Menü-Navigation-Fragen
    /// - Null-sichere Eingabebehandlung mit automatischem Trimming
    /// - Deutsche Benutzerführung entsprechend der Projektkonventionen
    /// 
    /// Verwendung in:
    /// - Program.cs (Hauptmenü-Entscheidungen)
    /// - MatheMenue.cs (Menü-Navigation und Bestätigungen)
    /// - WissenschaftsMenue.cs (Untermenü-Navigation)
    /// - Rechenwiederholung.cs (Wiederholungsbestätigungen)
    /// 
    /// Implementiert: Oktober 2025 - Refactoring zur Eliminierung von Program.AskYesNo
    /// Letzte Aktualisierung: November 2025 - Erweiterte Kommentierung
    /// </remarks>
    public static class UIHelper
    {
        /// <summary>
        /// Stellt eine standardisierte Ja/Nein-Abfrage an den Benutzer und wertet die Antwort aus.
        /// </summary>
        /// <param name="prompt">
        /// Die Frage, die dem Benutzer angezeigt wird (ohne "(j = ja / n = nein)" Suffix,
        /// dieses wird automatisch hinzugefügt).
        /// </param>
        /// <returns>
        /// <c>true</c>, wenn die Benutzereingabe mit 'j' (case-insensitive) beginnt;
        /// <c>false</c> für alle anderen Eingaben einschließlich leerer Eingaben.
        /// </returns>
        /// <remarks>
        /// Verhalten der Methode:
        /// - Zeigt automatisch das Suffix "(j = ja / n = nein): " an
        /// - Behandelt null-Rückgaben von Console.ReadLine() sicher
        /// - Konvertiert Eingaben zu Kleinbuchstaben für case-insensitive Vergleich
        /// - Trimmt Leerzeichen von Benutzereingaben
        /// - Wertet nur Eingaben, die mit 'j' beginnen, als Zustimmung
        /// 
        /// Beispiele gültiger Ja-Antworten: "j", "ja", "J", "JA", "yes" (da es mit 'j' beginnt)
        /// Alle anderen Eingaben werden als Nein interpretiert.
        /// </remarks>
        public static bool AskYesNo(string prompt)
        {
            Console.Write($"{prompt} (j = ja / n = nein): ");
            var input = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            return input.StartsWith("j");
        }

        /// <summary>
        /// Standardisierte Abfrage, ob der Benutzer im aktuellen Mathemenü bleiben möchte.
        /// </summary>
        /// <returns>
        /// <c>true</c>, wenn der Benutzer im Mathemenü bleiben möchte;
        /// <c>false</c>, wenn er das Menü verlassen möchte.
        /// </returns>
        /// <remarks>
        /// Diese Methode wird häufig nach mathematischen Operationen verwendet, um zu fragen,
        /// ob weitere Berechnungen durchgeführt werden sollen. Sie stellt eine konsistente
        /// Formulierung sicher und ist Teil des Menü-Navigationsflusses.
        /// 
        /// Verwendung: Nach jeder Berechnung im MatheMenue und WissenschaftsMenue
        /// </remarks>
        public static bool ConfirmStayInMenu() => AskYesNo("Möchtest du im Mathemenü bleiben?");

        /// <summary>
        /// Standardisierte Abfrage, ob zum Hauptmenü zurückgekehrt werden soll.
        /// </summary>
        /// <returns>
        /// <c>true</c>, wenn der Benutzer zum Hauptmenü zurückkehren möchte;
        /// <c>false</c>, wenn das Programm beendet werden soll.
        /// </returns>
        /// <remarks>
        /// Diese Methode wird verwendet, wenn der Benutzer ein Untermenü verlassen möchte.
        /// Sie bietet die Option, entweder zum Hauptmenü zurückzukehren oder das gesamte
        /// Programm zu beenden. Dies ist Teil der hierarchischen Menüstruktur.
        /// 
        /// Verwendung: Beim Verlassen von MatheMenue oder WissenschaftsMenue
        /// </remarks>
        public static bool ConfirmReturnToMain() => AskYesNo("Möchtest du zum Hauptmenü zurückkehren?");
    }
}
