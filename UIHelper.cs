using System;

namespace Konsolenrechner2
{
    /// <summary>
    /// Zentrale Hilfsklasse für häufig verwendete Konsolen-Interaktionen (ja/nein Abfragen).
    /// </summary>
    public static class UIHelper
    {
        /// <summary>
        /// Fragt den Benutzer eine Ja/Nein Frage und wertet 'j' als Ja aus.
        /// </summary>
        /// <param name="prompt">Die Frage, die angezeigt wird (ohne Suffix).</param>
        /// <returns>True, wenn die Antwort mit 'j' beginnt; sonst false.</returns>
        public static bool AskYesNo(string prompt)
        {
            Console.Write($"{prompt} (j = ja / n = nein): ");
            var input = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            return input.StartsWith("j");
        }

        /// <summary>
        /// Einfache Standardabfrage, ob im Menü weitergemacht werden soll.
        /// </summary>
        /// <returns>True, wenn der Benutzer im Menü bleiben möchte.</returns>
        public static bool ConfirmStayInMenu() => AskYesNo("Möchtest du im Mathemenü bleiben?");

        /// <summary>
        /// Abfrage, ob zum Hauptmenü zurückgekehrt werden soll.
        /// </summary>
        public static bool ConfirmReturnToMain() => AskYesNo("Möchtest du zum Hauptmenü zurückkehren?");
    }
}
