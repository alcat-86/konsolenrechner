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

namespace Konsolenrechner2
{
    /// <summary>
    /// Minimal Program Entry Point - Delegation an MainMenu für saubere Architektur.
    /// </summary>
    /// <remarks>
    /// <para><strong>Copyright © 2025 jirikii. Alle Rechte vorbehalten.</strong></para>
    /// 
    /// Diese Klasse fungiert nur noch als minimaler Einstiegspunkt der Anwendung.
    /// Die gesamte Menü-Logik wurde in spezialisierte Klassen ausgelagert:
    /// 
    /// **Architektonische Delegation:**
    /// - MainMenu.cs: Hauptmenü-Verwaltung und Navigation
    /// - SettingsMenu.cs: Einstellungen-Menü mit Theme-System
    /// - MatheMenue.cs: Mathematische Operationen
    /// - HistoryManager.cs: Rechenhistorie-Verwaltung
    /// - SettingsManager.cs: JSON-basierte Einstellungen
    /// 
    /// **Verantwortlichkeiten von Program.cs:**
    /// - Minimaler Programmstart
    /// - Manager-Instanzen erstellen
    /// - Delegation an MainMenu
    /// - Graceful Shutdown
    /// - Kritische Fehlerbehandlung
    /// 
    /// **Clean Code Prinzipien:**
    /// - Single Responsibility: Nur Programmstart
    /// - Dependency Injection: Manager werden injected
    /// - Separation of Concerns: UI-Logik in separaten Klassen
    /// - Maintainability: Kleine, fokussierte Klassen
    /// 
    /// **V3.0 Modernisierung:**
    /// - Von monolithischer zu modularer Architektur
    /// - Theme-System Integration
    /// - JSON-basierte Konfiguration
    /// - Professionelle Fehlerbehandlung
    /// 
    /// Letzte Überarbeitung: November 2025 - Komplette Architektur-Refaktorierung
    /// </remarks>
    /// <seealso cref="MainMenu"/>
    /// <seealso cref="SettingsMenu"/>
    /// <seealso cref="SettingsManager"/>
    /// <seealso cref="HistoryManager"/>
    class Program
    {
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
        /// Einstiegspunkt der Anwendung - minimaler Code, Delegation an MainMenu.
        /// </summary>
        /// <remarks>
        /// Diese Main-Methode folgt dem Clean Code Prinzip der minimalen Verantwortlichkeit:
        /// 1. Manager-Instanzen erstellen
        /// 2. MainMenu erstellen und starten  
        /// 3. Graceful Shutdown verwalten
        /// 4. Kritische Fehler abfangen
        /// 
        /// Alle UI-Logik wurde in MainMenu.cs ausgelagert für bessere Wartbarkeit.
        /// </remarks>
        static void Main()
        {
            try
            {
                Console.WriteLine("🚀 Konsolenrechner 2.0 V3.0 startet...");
                
                // Alle Manager-Instanzen erstellen
                var historyManager = new HistoryManager();
                var settingsManager = SettingsManager.Load();
                
                Console.WriteLine("✅ Manager initialisiert.");
                
                // MainMenu erstellen und starten
                var mainMenu = new MainMenu(historyManager, settingsManager);
                bool success = mainMenu.Start();
                
                // Programm ordnungsgemäß beenden
                if (success)
                {
                    Console.WriteLine("👋 Programm erfolgreich beendet.");
                }
                else
                {
                    Console.WriteLine("⚠️  Programm mit Fehlern beendet.");
                    Environment.Exit(1);
                }
            }
            catch (Exception fatal)
            {
                Console.WriteLine($"💀 Kritischer Fehler beim Programmstart: {fatal.Message}");
                Logger.Default.Add($"Fatal startup exception: {fatal}");
                Environment.Exit(1);
            }
        }
    }
}