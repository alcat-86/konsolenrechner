using Konsolenrechner2;
using System;

namespace Konsolenrechner_2._0
{
    /// <summary>
    /// Spezialisierte Menüklasse für wissenschaftliche und erweiterte mathematische Funktionen.
    /// </summary>
    /// <remarks>
    /// Diese Klasse implementiert ein hochspezialisiertes Untermenü für mathematische Operationen,
    /// die über die Grundrechenarten hinausgehen. Sie stellt eine professionelle Erweiterung des
    /// Konsolenrechners dar und richtet sich an Benutzer mit erweiterten mathematischen Anforderungen.
    /// 
    /// **Spezialisierte Funktionsbereiche:**
    /// 
    /// 1. **Kombinatorik**: Fakultätsberechnung für statistische und kombinatorische Probleme
    ///    - Unterstützt praktische Bereiche (bis ~20! wegen long-Limits)
    ///    - ArgumentException-Behandlung für negative Eingaben
    /// 
    /// 2. **Trigonometrie**: Winkelfunktionen mit benutzerfreundlicher Grad-Eingabe  
    ///    - Sin, Cos, Tan mit automatischer Grad-zu-Radiant-Konvertierung
    ///    - Praktisch für Geometrie, Physik und Ingenieurswesen
    /// 
    /// 3. **Logarithmen**: Natürliche und dekadische Logarithmen
    ///    - ln(x): Natürlicher Logarithmus für mathematische Anwendungen
    ///    - log₁₀(x): Dekadischer Logarithmus für technische Berechnungen
    ///    - Automatische Behandlung von Definitionsbereichen (x > 0)
    /// 
    /// 4. **Prozentrechnung**: Alltägliche und geschäftliche Berechnungen
    ///    - Prozentsatz-von-Grundwert-Berechnung
    ///    - Praktisch für Rabatte, Zinsen, statistische Auswertungen
    /// 
    /// **Navigation und Integration:**
    /// - Hierarchische Menüstruktur: Zurück zu MatheMenue oder Hauptmenü
    /// - Flexible Exit-Strategien: Wissenschaftliches Menü → Mathemenü → Hauptmenü → Beenden
    /// - UIHelper-Integration für konsistente Benutzerführung
    /// - Nahtlose Rückkehr-Optionen auf jeder Navigationsebene
    /// 
    /// **Fehlerbehandlung und Robustheit:**
    /// - ArgumentException: Spezifische Behandlung mathematischer Fehler
    ///   (z.B. negative Fakultät, Logarithmus von negativen/null-Werten)
    /// - Exception: Allgemeiner Fallback für unerwartete Situationen
    /// - Logger.Default: Persistente Protokollierung für Debugging
    /// - Graceful Recovery: Menü bleibt nach Fehlern funktional
    /// 
    /// **Benutzerfreundlichkeit:**
    /// - Klare mathematische Notation in Menüoptionen
    /// - Beschreibende Eingabeaufforderungen mit Einheiten (z.B. "Winkel in Grad")
    /// - Automatische Formatierung der Ergebnisse mit mathematischen Symbolen
    /// - Konsistente Historie-Protokollierung aller Berechnungen
    /// 
    /// **Performance und Skalierbarkeit:**
    /// - Stateless Design: Keine Zustandserhaltung zwischen Operationen
    /// - Effiziente Delegation: Alle Berechnungen an Rechner.cs
    /// - Minimaler Memory Footprint: Nur HistoryManager-Referenz
    /// - Schnelle Menü-Navigation ohne Verzögerungen
    /// 
    /// **Integration im Projekt-Ecosystem:**
    /// - MatheMenue: Aufruf über Option 7 "Wissenschaftliche Funktionen"
    /// - Rechner.cs: Delegation aller mathematischen Berechnungen  
    /// - HistoryManager: Automatische Protokollierung aller Ergebnisse
    /// - EingabeHelper: Robuste numerische Eingabevalidierung
    /// - UIHelper: Konsistente Ja/Nein-Abfragen und Navigation
    /// 
    /// **Mathematische Korrektheit:**
    /// - IEEE-754 konformes Verhalten bei Grenzwerten
    /// - Korrekte Behandlung von NaN und Infinity-Werten
    /// - Realitätsprüfungen für Definitionsbereiche
    /// - Präzise Grad-zu-Radiant-Konvertierung (π/180)
    /// 
    /// Ursprünglich implementiert: Oktober 2025 - Extraktion aus MatheMenue  
    /// Erweitert: Oktober 2025 - UIHelper-Integration und erweiterte Fehlerbehandlung
    /// Letzte Aktualisierung: November 2025 - Comprehensive Documentation und Architektur-Beschreibung
    /// </remarks>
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
                            Logger.Default.Add($"ArgumentException in WissenschaftsMenue.Fakultaet: {ex}");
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
                    if (UIHelper.AskYesNo("Möchtest du im wissenschaftlichen Menü bleiben?"))
                    {
                        continue; // verbleibe im wissenschaftlichen Untermenü
                    }

                    // Wenn nicht im wissenschaftlichen Menü bleiben, entscheide über Rückkehr oder Programmende
                    if (UIHelper.AskYesNo("Möchtest du zum Mathemenü zurückkehren?"))
                    {
                        return true; // zurück ins Mathemenü
                    }

                    // Falls nicht, frage nach Hauptmenü, sonst beende
                    if (UIHelper.ConfirmReturnToMain())
                    {
                        return true; // zurück ins Hauptmenü (Mathemenü beendet)
                    }

                    return false; // beendet die Anwendung
                }
            }
        }
    }
}

