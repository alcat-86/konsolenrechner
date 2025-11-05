using Konsolenrechner2;
using System;

namespace Konsolenrechner_2._0
{
    /// <summary>
    /// Bietet das interaktive Mathemenü für den Konsolenrechner an.
    /// </summary>
    /// <remarks>
    /// Die Klasse stellt ein Menü bereit, über das der Benutzer grundlegende
    /// mathematische Operationen auswählen und ausführen kann. Ergebnisse
    /// werden in die gemeinsam genutzte <see cref="HistoryManager"/>-Instanz
    /// geschrieben.
    /// </remarks>
    public class MatheMenue
    {
        private readonly HistoryManager historyManager;

        /// <summary>
        /// Initialisiert eine neue Instanz des <see cref="MatheMenue"/> mit einer
        /// vorhandenen <see cref="HistoryManager"/>-Instanz.
        /// </summary>
        /// <param name="historyManager">Die gemeinsame Historienverwaltung, in die Ergebnisse geschrieben werden.</param>
        public MatheMenue(HistoryManager historyManager)
        {
            this.historyManager = historyManager ?? throw new ArgumentNullException(nameof(historyManager));
        }

        /// <summary>
        /// Startet das Mathemenü und verarbeitet Benutzereingaben solange, bis
        /// der Benutzer das Menü verlässt oder das Programm beendet werden soll.
        /// </summary>
        /// <returns>
        /// <c>true</c>, wenn der Aufrufer (z. B. das Hauptmenü) weiterlaufen soll;
        /// <c>false</c>, wenn die Anwendung beendet werden soll.
        /// </returns>
        public bool Start()
        {
            while (true)
            {
                // Menüausgabe: Übersicht der verfügbaren Operationen
                Console.WriteLine("\nMathemenü — bitte wähle eine Option:");
                Console.WriteLine("(1) Addieren (a + b)");
                Console.WriteLine("(2) Subtrahieren (a - b)");
                Console.WriteLine("(3) Multiplizieren (a * b)");
                Console.WriteLine("(4) Dividieren (a / b)");
                Console.WriteLine("(5) Potenzieren (a ^ b)");
                Console.WriteLine("(6) Wurzelziehen (b-te Wurzel von a)");
                Console.WriteLine("(7) Wissenschaftliche Funktionen");
                Console.WriteLine("(8) Rechenhistorie anzeigen");
                Console.WriteLine("(9) Rechenhistorie löschen");
                Console.WriteLine("(10) Zurück zum Hauptmenü");
                Console.Write("Auswahl: ");
                string auswahl = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                switch (auswahl)
                {
                    case "1":
                        Console.WriteLine("Bitte erste Zahl eingeben:");
                        int wert1 = EingabeHelper.EingabeInt("erste Zahl: ");

                        Console.WriteLine("Bitte zweite Zahl eingeben:");
                        int wert2 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        int summe = Rechner.Addiere(wert1, wert2);

                        Console.WriteLine($"Ergebnis: {wert1} + {wert2} = {summe}");
                        historyManager.Add($"{wert1} + {wert2} = {summe}");

                        break;

                    case "2":
                        Console.WriteLine("Bitte erste Zahl eingeben:");
                        int wert3 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("Bitte zweite Zahl eingeben:");
                        int wert4 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        int summe2 = Rechner.Subtrahiere(wert3, wert4);
                        Console.WriteLine($"Ergebnis: {wert3} - {wert4} = {summe2}");
                        historyManager.Add($"{wert3} - {wert4} = {summe2}");

                        break;

                    case "3":
                        Console.WriteLine("Bitte erste Zahl eingeben:");
                        int wert5 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("Bitte zweite Zahl eingeben:");
                        int wert6 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        int summe3 = Rechner.Multipliziere(wert5, wert6);
                        Console.WriteLine($"Ergebnis: {wert5} * {wert6} = {summe3}");
                        historyManager.Add($"{wert5} * {wert6} = {summe3}");

                        break;

                    case "4":
                        Console.WriteLine("Bitte Dividend eingeben:");
                        double wert7 = EingabeHelper.EingabeDouble("Dividend: ");
                        Console.WriteLine("Bitte Divisor eingeben:");
                        double wert8 = EingabeHelper.EingabeDouble("Divisor: ");

                        if (wert8 == 0)
                        {
                            Console.WriteLine("Fehler: Division durch Null ist nicht erlaubt.");
                            historyManager.Add($"{wert7} / {wert8} = undefined");
                        }
                        else
                        {
                            double summe4 = Rechner.Dividiere(wert7, wert8);
                            Console.WriteLine($"Ergebnis: {wert7} / {wert8} = {summe4}");
                            historyManager.Add($"{wert7} / {wert8} = {summe4}");
                        }

                        break;

                    case "5":
                        Console.WriteLine("Bitte Basis (ganze Zahl) eingeben:");
                        int wert9 = EingabeHelper.EingabeInt("Basis: ");
                        Console.WriteLine("Bitte Exponent (ganze Zahl) eingeben:");
                        int wert10 = EingabeHelper.EingabeInt("Exponent: ");

                        double summe5 = Rechner.Potenzieren(wert9, wert10);
                        Console.WriteLine($"Ergebnis: {wert9} ^ {wert10} = {summe5}");
                        historyManager.Add($"{wert9} ^ {wert10} = {summe5}");

                        break;

                    case "6":
                        Console.WriteLine("Bitte Radikand eingeben (Zahl, aus der die Wurzel gezogen wird):");
                        double wert11 = EingabeHelper.EingabeDouble("Radikand: ");
                        Console.WriteLine("Bitte Wurzelgrad eingeben (z. B. 2 für Quadratwurzel):");
                        double wert12 = EingabeHelper.EingabeDouble("Wurzelgrad: ");

                        double summe6 = Rechner.WurzelZiehen(wert11, wert12);
                        Console.WriteLine($"Ergebnis: {wert11}^(1/{wert12}) = {summe6}");
                        historyManager.Add($"{wert11}^(1/{wert12}) = {summe6}");

                        break;

                    case "7":
                        // Wissenschaftliches Untermenü. Rückgabewert steuert, ob Anwendung weiterläuft.
                        var wissMenu = new WissenschaftsMenue(historyManager);
                        bool wissResult = wissMenu.Start();
                        if (!wissResult)
                            return false; // Benutzer wünscht Programmende
                        // wenn wissResult == true, einfach Menü neu anzeigen
                        break;

                    case "8":
                        // Rechenhistorie anzeigen
                        historyManager.Anzeigen();
                        break;

                    case "9":
                        // Rechenhistorie löschen
                        historyManager.Loeschen();
                        Console.WriteLine("Rechenhistorie gelöscht.");
                        break;

                    case "10":
                        // Zurück ins Hauptmenü
                        if (ZumHauptmenue())
                            return true; // zurück zum Hauptmenü
                        else
                            return false; // Programm beenden

                    default:
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }

                // Einheitliche Rückfrage nach jeder Operation (außer wenn der Benutzer direkt ins Hauptmenü wollte)
                if (!AskYesNo("Möchtest du im Mathemenü bleiben? (j/n)"))
                {
                    if (ZumHauptmenue())
                        return true; // zurück zum Hauptmenü
                    return false; // Anwendung beenden
                }
            }
        }

        // --- Hilfsmethoden für Ja/Nein-Abfragen (lokal, damit das Menü unabhängig ist) ---
        private bool AskYesNo(string prompt)
        {
            Console.WriteLine(prompt);
            return (Console.ReadLine() ?? string.Empty).Trim().ToLower() == "j";
        }

        private bool ZumHauptmenue() => AskYesNo("Möchtest du zum Hauptmenü zurückkehren? (j/n)");
    }
}
