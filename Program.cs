// ============================================================================
// Konsolenrechner 2.0 - Professional Console Calculator
// ============================================================================
// Copyright © 2025 jirikii. Alle Rechte vorbehalten.
// 
// Dieses Werk ist urheberrechtlich geschützt. Jede Verwertung, die nicht 
// ausdrücklich vom Urheberrechtsgesetz zugelassen ist, bedarf der vorherigen
// Zustimmung des Autors.
// ============================================================================

using Konsolenrechner_2._0;
using System;
using System.Collections.Generic;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Hauptprogrammklasse und Einstiegspunkt für den Konsolenrechner 2.0 mit modularer Menüarchitektur.
    /// </summary>
    /// <remarks>
    /// Diese Klasse fungiert als zentraler Koordinator der Anwendung und implementiert das Hauptmenü
    /// sowie die grundlegende Anwendungslogik. Sie folgt einer modernen, modularen Architektur, die
    /// mathematische Operationen an spezialisierte Menüklassen delegiert.
    /// 
    /// **Architektonische Verantwortlichkeiten:**
    /// - Anwendungsinitialisierung und -koordination
    /// - Hauptmenü-Verwaltung mit erweiterter Funktionalität  
    /// - Zentrale Fehlerbehandlung und Logging-Koordination
    /// - HistoryManager-Instanz-Verwaltung für das gesamte Projekt
    /// - Graceful Shutdown und Exception Recovery
    /// 
    /// **Menüstruktur (Hauptmenü):**
    /// 1. Mathematische Operationen → Delegation an MatheMenue.cs
    /// 2. Rechenhistorie anzeigen → Direkte HistoryManager-Integration  
    /// 3. Rechenhistorie löschen → Mit Sicherheitsabfrage über UIHelper
    /// 4. Programm beenden → Sauberer Anwendungsabschluss
    /// 
    /// **Delegation und Integration:**
    /// - MatheMenue: Grundrechenarten und wissenschaftliche Operationen
    /// - WissenschaftsMenue: Erweiterte mathematische Funktionen (via MatheMenue)
    /// - UIHelper: Konsistente Benutzerinteraktionen projektweise  
    /// - HistoryManager: Persistente Speicherung aller Berechnungen
    /// - Logger.Default: Zentrale Fehlerprotokollierung
    /// 
    /// **Fehlerbehandlung-Strategie:**
    /// - Try-Catch-Hierarchie: Spezifische → Allgemeine Exception-Behandlung
    /// - IOException/UnauthorizedAccessException: Dateizugriffsfehler  
    /// - Exception: Fallback für unerwartete Situationen
    /// - Logging: Alle Fehler werden persistent protokolliert
    /// - Recovery: Programm bleibt nach Fehlern funktionsfähig
    /// 
    /// **Legacy-Kompatibilität:**
    /// - AskYesNo(): Wrapper-Methode für UIHelper-Integration  
    /// - ZurueckZumMenue()/ZumHauptmenue(): Backward-Compatibility-Layer
    /// - Sanfte Migration von monolithischer zu modularer Struktur
    /// 
    /// **Entwicklungshistorie:**
    /// - V1.0 (Oktober 2025): Monolithische Struktur mit allem in einer Klasse
    /// - V2.0 (Oktober 2025): Modularisierung in spezialisierte Menüklassen  
    /// - V2.1 (Oktober 2025): UIHelper-Integration und Code-Cleanup
    /// - V2.2 (November 2025): Wiederholungs-Funktionalität und erweiterte Dokumentation
    /// 
    /// Letzte größere Überarbeitung: November 2025 - Umfassende Kommentierung
    /// </remarks>
    /// <seealso cref="MatheMenue"/>
    /// <seealso cref="WissenschaftsMenue"/>
    /// <seealso cref="Rechner"/>
    /// <seealso cref="EingabeHelper"/>
    /// <seealso cref="HistoryManager"/>
    /// <seealso cref="UIHelper"/>
    /// <seealso cref="Logger"/>
    class Program
    {
        /// <summary>
        /// Gemeinsame <see cref="HistoryManager"/>-Instanz für das Programm.
        /// </summary>
        private static readonly HistoryManager historyManager = new HistoryManager();

        /// <summary>
        /// Allgemeine Ja/Nein-Abfrage-Hilfsmethode. Gibt <c>true</c> zurück, wenn der Benutzer mit 'j' (ja) antwortet.
        /// Die Methode zeigt ein konsistentes Suffix "(j = ja / n = nein)" an.
        /// </summary>
        /// <param name="prompt">Die Frage, die dem Benutzer gestellt wird (ohne Suffix für j/n).</param>
        /// <returns><c>true</c>, wenn der Benutzer 'j' eingibt; andernfalls <c>false</c>.</returns>
        public static bool AskYesNo(string prompt)
        {
            Console.Write($"{prompt} (j = ja / n = nein): ");
            var input = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            return input.StartsWith("j");
        }

        /// <summary>
        /// Fragt den Benutzer, ob er zum Mathemenü zurückkehren möchte.
        /// </summary>
        static bool ZurueckZumMenue() => AskYesNo("Möchtest du zum Mathemenü zurückkehren?");

        /// <summary>
        /// Fragt den Benutzer, ob er zum Hauptmenü zurückkehren möchte.
        /// </summary>
        static bool ZumHauptmenue() => AskYesNo("Möchtest du zum Hauptmenü zurückkehren?");

        /// <summary>
        /// Einstiegspunkt der Anwendung. Zeigt das Hauptmenü an und startet das Mathemenü bei Auswahl.
        /// </summary>
        static void Main()
        {
            var matheMenu = new MatheMenue(historyManager);

            try
            {
                while (true)
                {
                    try
                    {
                        Console.WriteLine("\nHauptmenü — bitte wähle eine Option:");
                        Console.WriteLine("(1) Mathematische Operationen (grundlegende und erweiterte Funktionen)");
                        Console.WriteLine("(2) Rechenhistorie anzeigen");
                        Console.WriteLine("(3) Rechenhistorie löschen");
                        Console.WriteLine("(4) Beenden");
                        Console.Write("Auswahl: ");

                        var choice = (Console.ReadLine() ?? string.Empty).Trim();

                        if (choice == "1")
                        {
                            bool weiter = matheMenu.Start();
                            if (!weiter) break;
                        }
                        else if (choice == "2")
                        {
                            // Anzeigen intern behandelt mögliche Fehler
                            historyManager.Anzeigen();
                        }
                        else if (choice == "3")
                        {
                            if (AskYesNo("Bist du sicher, dass du die Rechenhistorie löschen möchtest?"))
                            {
                                historyManager.Loeschen();
                                Console.WriteLine("Rechenhistorie gelöscht.");
                            }
                            else
                            {
                                Console.WriteLine("Löschen abgebrochen.");
                            }
                        }
                        else if (choice == "4")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Ungültige Auswahl. Bitte 1–4 wählen.");
                        }
                    }
                    catch (IOException ioEx)
                    {
                        // z. B. Probleme beim Lesen/Schreiben von Dateien
                        Console.WriteLine($"E/A Fehler: {ioEx.Message}");
                        Logger.Default.Add($"IOException im Hauptmenü: {ioEx}");
                    }
                    catch (UnauthorizedAccessException uaEx)
                    {
                        Console.WriteLine($"Zugriffsfehler: {uaEx.Message}");
                        Logger.Default.Add($"UnauthorizedAccessException im Hauptmenü: {uaEx}");
                    }
                    catch (Exception ex)
                    {
                        // Unerwartete Ausnahme: loggen und Menü erneut zeigen
                        Console.WriteLine($"Unerwarteter Fehler im Hauptmenü: {ex.Message}");
                        Logger.Default.Add($"Unbehandelte Exception im Hauptmenü: {ex}");
                    }
                }
            }
            catch (Exception fatal)
            {
                // Globaler Fallback: falls etwas wirklich schiefgeht, eine Meldung und Beenden
                Console.WriteLine($"Schwerwiegender Fehler: {fatal.Message}");
                Logger.Default.Add($"Fatal exception im Main: {fatal}");
            }
        }
    }
}
