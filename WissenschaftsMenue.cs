using Konsolenrechner2;
using System;

namespace Konsolenrechner_2._0
{
    /// <summary>
    /// Wissenschaftliches Untermenü für erweiterte Funktionen (Fakultät, Trigonometrie, Logarithmen, Prozentrechnung).
    /// </summary>
    public class WissenschaftsMenue
    {
        private readonly HistoryManager historyManager;

        /// <summary>
        /// Initialisiert eine neue Instanz des wissenschaftlichen Menüs mit einer HistoryManager-Instanz.
        /// </summary>
        public WissenschaftsMenue(HistoryManager historyManager)
        {
            this.historyManager = historyManager ?? throw new ArgumentNullException(nameof(historyManager));
        }

        /// <summary>
        /// Startet das wissenschaftliche Menü und verarbeitet Benutzereingaben.
        /// </summary>
        /// <returns>
        /// <c>true</c>, um zum Mathemenü zurückzukehren; <c>false</c>, um die Anwendung zu beenden.
        /// </returns>
        public bool Start()
        {
            while (true)
            {
                Console.WriteLine("\nWissenschaftliche Funktionen — bitte wählen:");
                Console.WriteLine("(1) Fakultät (n!)");
                Console.WriteLine("(2) Sinus (Grad)");
                Console.WriteLine("(3) Kosinus (Grad)");
                Console.WriteLine("(4) Tangens (Grad)");
                Console.WriteLine("(5) Natürlicher Logarithmus (ln)");
                Console.WriteLine("(6) Logarithmus zur Basis 10 (log10)");
                Console.WriteLine("(7) Prozentrechnung");
                Console.WriteLine("(8) Zurück zum Mathemenü");
                Console.Write("Auswahl: ");

                string auswahl2 = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                switch (auswahl2)
                {
                    case "1":
                        Console.WriteLine("Fakultät (n!) ausgewählt.");
                        int n = EingabeHelper.EingabeInt("Bitte eine nicht-negative ganze Zahl für die Fakultät eingeben: ");
                        try
                        {
                            long fakultaet = Rechner.Fakultaet(n);
                            Console.WriteLine($"Ergebnis: {n}! = {fakultaet}");
                            historyManager.Add($"{n}! = {fakultaet}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Fehler: {ex.Message}");
                            historyManager.Add($"Fakultät von {n} konnte nicht berechnet werden: {ex.Message}");
                        }
                        break;

                    case "2":
                        Console.WriteLine("Sinus (Grad) ausgewählt.");
                        double gradSin = EingabeHelper.EingabeDouble("Bitte den Winkel in Grad eingeben: ");
                        double sinWert = Rechner.Sin(gradSin);
                        Console.WriteLine($"Ergebnis: sin({gradSin}°) = {sinWert}");
                        historyManager.Add($"sin({gradSin}°) = {sinWert}");
                        break;

                    case "3":
                        Console.WriteLine("Kosinus (Grad) ausgewählt.");
                        double gradCos = EingabeHelper.EingabeDouble("Bitte den Winkel in Grad eingeben: ");
                        double cosWert = Rechner.Cos(gradCos);
                        Console.WriteLine($"Ergebnis: cos({gradCos}°) = {cosWert}");
                        historyManager.Add($"cos({gradCos}°) = {cosWert}");
                        break;

                    case "4":
                        Console.WriteLine("Tangens (Grad) ausgewählt.");
                        double gradTan = EingabeHelper.EingabeDouble("Bitte den Winkel in Grad eingeben: ");
                        double tanWert = Rechner.Tan(gradTan);
                        Console.WriteLine($"Ergebnis: tan({gradTan}°) = {tanWert}");
                        historyManager.Add($"tan({gradTan}°) = {tanWert}");
                        break;

                    case "5":
                        Console.WriteLine("Natürlicher Logarithmus (ln) ausgewählt.");
                        double xLn = EingabeHelper.EingabeDouble("Bitte eine positive Zahl eingeben: ");
                        double lnWert = Rechner.LogNatuerlich(xLn);
                        Console.WriteLine($"Ergebnis: ln({xLn}) = {lnWert}");
                        historyManager.Add($"ln({xLn}) = {lnWert}");
                        break;

                    case "6":
                        Console.WriteLine("Logarithmus zur Basis 10 (log10) ausgewählt.");
                        double xLog10 = EingabeHelper.EingabeDouble("Bitte eine positive Zahl eingeben: ");
                        double log10Wert = Rechner.LogZehner(xLog10);
                        Console.WriteLine($"Ergebnis: log10({xLog10}) = {log10Wert}");
                        historyManager.Add($"log10({xLog10}) = {log10Wert}");
                        break;

                    case "7":
                        Console.WriteLine("Prozentrechnung ausgewählt.");
                        double grundwert = EingabeHelper.EingabeDouble("Bitte den Grundwert eingeben: ");
                        double prozent = EingabeHelper.EingabeDouble("Bitte den Prozentsatz eingeben: ");
                        double prozentWert = Rechner.Prozent(grundwert, prozent);
                        Console.WriteLine($"Ergebnis: {prozent}% von {grundwert} = {prozentWert}");
                        historyManager.Add($"{prozent}% von {grundwert} = {prozentWert}");
                        break;

                    case "8":
                        // Rückkehr zum Mathemenü
                        return true; // Zur Mathemenue zurück

                    default:
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }

                // Nach jeder Rechnung: einheitliche Rückfrage
                if (auswahl2 != "8")
                {
                    if (AskYesNo("Möchtest du im wissenschaftlichen Menü bleiben? (j/n)"))
                    {
                        continue; // verbleibe im wissenschaftlichen Untermenü
                    }

                    // Wenn nicht im wissenschaftlichen Menü bleiben, entscheide über Rückkehr oder Programmende
                    if (ZurueckZumMenue())
                    {
                        return true; // zurück ins Mathemenü
                    }

                    // Falls nicht, frage nach Hauptmenü, sonst beende
                    if (ZumHauptmenue())
                    {
                        return true; // zurück ins Hauptmenü (Mathemenü beendet)
                    }

                    return false; // beendet die Anwendung
                }
            }
        }

        // --- Lokale Hilfsmethoden ---
        private bool AskYesNo(string prompt)
        {
            Console.WriteLine(prompt);
            return (Console.ReadLine() ?? string.Empty).Trim().ToLower() == "j";
        }

        private bool ZurueckZumMenue() => AskYesNo("Möchtest du zum Mathemenü zurückkehren? (j/n)");

        private bool ZumHauptmenue() => AskYesNo("Möchtest du zum Hauptmenü zurückkehren? (j/n)");
    }
}

