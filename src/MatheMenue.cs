using Konsolenrechner2;
using System;

namespace Konsolenrechner_2._0
{
    /// <summary>
    /// Interaktive Menüklasse für mathematische Grundoperationen und erweiterte Funktionen.
    /// </summary>
    /// <remarks>
    /// Diese Klasse implementiert das Herzstück der mathematischen Benutzerinteraktion und stellt
    /// eine umfassende Suite von Rechenoperationen zur Verfügung. Sie fungiert als primärer
    /// Einstiegspunkt für alle mathematischen Aktivitäten der Anwendung.
    /// 
    /// **Funktionale Verantwortlichkeiten:**
    /// - Präsentation aller verfügbaren mathematischen Operationen
    /// - Benutzer-guided Eingabesammlung mit robuster Validierung
    /// - Delegation mathematischer Berechnungen an Rechner.cs
    /// - Automatische Protokollierung aller Ergebnisse in HistoryManager
    /// - Integration wissenschaftlicher Funktionen über WissenschaftsMenue
    /// - Konsistente UIHelper-basierte Benutzerführung
    /// 
    /// **Menü-Portfolio (11 Optionen):**
    /// 1-6: **Grundrechenarten** - Addition, Subtraktion, Multiplikation, Division, Potenzierung, Wurzelziehen
    /// 7: **Wissenschaftliches Untermenü** - Trigonometrie, Logarithmen, Fakultät, Prozentrechnung  
    /// 8-9: **Historie-Management** - Anzeige und Löschung der Rechenhistorie
    /// 10: **Navigation** - Rückkehr zum Hauptmenü mit Bestätigung
    /// 11: **Wiederholung** - Wiederholung der letzten Berechnung (neueste Funktion)
    /// 
    /// **Erweiterte Eingabevalidierung:**
    /// - Integer-Operationen: Grundrechenarten für exakte Ergebnisse
    /// - Double-Operationen: Division und wissenschaftliche Funktionen
    /// - Spezial-Validierung: Wurzeloperationen mit mathematischen Realitätsprüfungen
    /// - Division-durch-Null-Schutz: Explizite Behandlung mit "undefined"-Protokollierung
    /// 
    /// **Fehlerbehandlung-Architektur:**
    /// - ArgumentException: Bekannte mathematische Fehler (z.B. negative Fakultät)
    /// - Exception: Allgemeiner Fallback für unerwartete Situationen  
    /// - Logger.Default: Persistente Protokollierung aller Exception-Details
    /// - Graceful Recovery: Menü bleibt nach Fehlern funktionsfähig
    /// - Benutzer-Feedback: Verständliche Fehlermeldungen ohne technische Details
    /// 
    /// **Integration und Delegationspattern:**
    /// - HistoryManager: Dependency Injection über Konstruktor für Testbarkeit
    /// - EingabeHelper: Zentrale Validierung für numerische Eingaben
    /// - UIHelper: Konsistente Ja/Nein-Abfragen und Menü-Navigation  
    /// - WissenschaftsMenue: Delegation für erweiterte mathematische Funktionen
    /// - Rechenwiederholung: Statische Integration für Wiederholungslogik
    /// 
    /// **Benutzerfreundlichkeits-Features:**
    /// - Klare, beschreibende Menüoptionen mit mathematischer Notation
    /// - Schritt-für-Schritt-Eingabeführung mit aussagekräftigen Prompts
    /// - Automatische Ergebnisformatierung: "2 + 3 = 5"  
    /// - Flexible Navigation: Weitermachen, Hauptmenü oder Programm beenden
    /// - Wiederholungslogik: Schneller Zugriff auf vorherige Berechnungen
    /// 
    /// **Architektur-Evolution:**
    /// - V1.0: Monolithische Implementierung in Program.cs
    /// - V2.0: Extraktion in separate MatheMenue-Klasse für bessere Modularität
    /// - V2.1: UIHelper-Integration für konsistente Benutzerinteraktionen
    /// - V2.2: Wiederholungs-Funktionalität und erweiterte Fehlerbehandlung
    /// - V2.3: Comprehensive Documentation und erweiterte Eingabevalidierung
    /// 
    /// Ursprünglich extrahiert: Oktober 2025 - Modularisierung aus Program.cs
    /// Erweitert: Oktober 2025 - UIHelper-Integration und robuste Fehlerbehandlung  
    /// Erweitert: November 2025 - Wiederholungs-Feature und GetLetzterEintrag()
    /// Letzte Aktualisierung: November 2025 - Umfassende Dokumentation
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
                Console.WriteLine("(11) letzte Rechnung wiederholen");
                Console.Write("Auswahl: ");
                string auswahl = (Console.ReadLine() ?? string.Empty).Trim().ToLower();

                try
                {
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
                            // Verwende die Validierungsfunktionen aus EingabeHelper: zuerst Grad, dann Radikand
                            Console.WriteLine("Bitte Wurzelgrad eingeben (z. B. 2 für Quadratwurzel):");
                            double grad = EingabeHelper.EingabeWurzelGrad("Wurzelgrad: ");

                            Console.WriteLine("Bitte Radikand eingeben (Zahl, aus der die Wurzel gezogen wird):");
                            double radikand = EingabeHelper.EingabeRadikand("Radikand: ", grad);

                            double summe6 = Rechner.WurzelZiehen(radikand, grad);
                            Console.WriteLine($"Ergebnis: {radikand}^(1/{grad}) = {summe6}");
                            historyManager.Add($"{radikand}^(1/{grad}) = {summe6}");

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
                            if (UIHelper.ConfirmReturnToMain())
                                return true; // zurück zum Hauptmenü
                            else
                                return false; // Programm beenden

                        case "11":
                            Rechenwiederholung.WiederholeLetzteBerechnung(historyManager);
                            break;

                        default:
                            Console.WriteLine("Ungültige Eingabe!");
                            break;
                    }
                }
                catch (ArgumentException aex)
                {
                    // Bekannte Fehlerarten (z. B. ungültige Argumente für Rechner.Fakultaet)
                    Console.WriteLine($"Fehler bei der Verarbeitung: {aex.Message}");
                    Logger.Default.Add($"ArgumentException im MatheMenue: {aex}");
                }
                catch (Exception ex)
                {
                    // Unerwartete Fehler: loggen und Menü fortsetzen
                    Console.WriteLine($"Unerwarteter Fehler: {ex.Message}");
                    Logger.Default.Add($"Unbehandelte Exception im MatheMenue: {ex}");
                }

                // Einheitliche Rückfrage nach jeder Operation (außer wenn der Benutzer direkt ins Hauptmenü wollte)
                if (!UIHelper.ConfirmStayInMenu())
                {
                    if (UIHelper.ConfirmReturnToMain())
                        return true; // zurück zum Hauptmenü
                    return false; // Anwendung beenden
                }
            }
        }


    }
}
