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
    /// Gemeinsame <see cref="SettingsManager"/>-Instanz für das Programm.
    /// </summary>
    private static readonly SettingsManager settingsManager = SettingsManager.Load();        /// <summary>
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
        /// Zeigt das Einstellungs-Menü an und verarbeitet Benutzerauswahlen.
        /// </summary>
        static void ShowEinstellungsMenue()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n🔧 Einstellungen — bitte wähle eine Option:");
                    Console.WriteLine("(1) Theme ändern");
                    Console.WriteLine("(2) Schriftgröße ändern");
                    Console.WriteLine("(3) Sprache ändern");
                    Console.WriteLine("(4) Historie-Einstellungen");
                    Console.WriteLine("(5) Farben zurücksetzen");
                    Console.WriteLine("(6) Einstellungen zurücksetzen");
                    Console.WriteLine("(7) Zurück zum Hauptmenü");
                    Console.Write("Auswahl: ");

                    var choice = (Console.ReadLine() ?? string.Empty).Trim();

                    if (choice == "1")
                    {
                        ShowThemeMenue();
                    }
                    else if (choice == "2")
                    {
                        ShowSchriftgroesseMenue();
                    }
                    else if (choice == "3")
                    {
                        ShowSpracheMenue();
                    }
                    else if (choice == "4")
                    {
                        ShowHistorieMenue();
                    }
                    else if (choice == "5")
                    {
                        SettingsManager.ResetColors();
                    }
                    else if (choice == "6")
                    {
                        ResetEinstellungen();
                    }
                    else if (choice == "7")
                    {
                        break; // Zurück zum Hauptmenü
                    }
                    else
                    {
                        Console.WriteLine("❌ Ungültige Auswahl. Bitte 1–7 wählen.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Fehler im Einstellungs-Menü: {ex.Message}");
                    Logger.Default.Add($"Exception in ShowEinstellungsMenue: {ex}");
                }
            }
        }

        /// <summary>
        /// Theme-Wechsel Menü anzeigen und verarbeiten.
        /// </summary>
        static void ShowThemeMenue()
        {
            Console.WriteLine("\n🎨 Theme ändern:");
            
            var currentTheme = settingsManager.GetCurrentTheme();
            if (currentTheme != null)
            {
                Console.WriteLine($"Aktuelles Theme: {currentTheme.Name} ({currentTheme.TextColor} auf {currentTheme.BackgroundColor})");
            }
            
            Console.WriteLine("\nVerfügbare Themes:");
            for (int i = 0; i < settingsManager.Themes.Count; i++)
            {
                var theme = settingsManager.Themes[i];
                string marker = theme.Name == settingsManager.SelectedTheme ? "👉" : "  ";
                Console.WriteLine($"{marker} ({i + 1}) {theme.Name} - {theme.TextColor} auf {theme.BackgroundColor}");
            }
            
            Console.Write("\nNeues Theme wählen (Nummer oder Name): ");
            var input = (Console.ReadLine() ?? string.Empty).Trim();
            
            // Nummer eingegeben?
            if (int.TryParse(input, out int themeIndex) && themeIndex >= 1 && themeIndex <= settingsManager.Themes.Count)
            {
                var selectedTheme = settingsManager.Themes[themeIndex - 1];
                if (settingsManager.ChangeTheme(selectedTheme.Name))
                {
                    settingsManager.Save();
                    settingsManager.ApplyCurrentTheme(); // 🎨 Theme sofort anwenden!
                    Console.WriteLine($"✅ Theme zu '{selectedTheme.Name}' geändert und angewendet!");
                }
            }
            // Name eingegeben?
            else if (settingsManager.ChangeTheme(input))
            {
                settingsManager.Save();
                settingsManager.ApplyCurrentTheme(); // 🎨 Theme sofort anwenden!
                Console.WriteLine($"✅ Theme zu '{input}' geändert und angewendet!");
            }
            else
            {
                Console.WriteLine("❌ Ungültiges Theme.");
            }
        }

        /// <summary>
        /// Schriftgröße ändern Menü.
        /// </summary>
        static void ShowSchriftgroesseMenue()
        {
            Console.WriteLine($"\n📏 Aktuelle Schriftgröße: {settingsManager.Display.FontSize}");
            Console.Write("Neue Schriftgröße eingeben (8-72): ");
            
            var input = (Console.ReadLine() ?? string.Empty).Trim();
            if (int.TryParse(input, out int fontSize) && fontSize >= 8 && fontSize <= 72)
            {
                settingsManager.Display.FontSize = fontSize;
                settingsManager.Save();
                Console.WriteLine($"✅ Schriftgröße auf {fontSize} geändert!");
            }
            else
            {
                Console.WriteLine("❌ Ungültige Schriftgröße. Bitte 8-72 eingeben.");
            }
        }

        /// <summary>
        /// Sprache ändern Menü (Placeholder).
        /// </summary>
        static void ShowSpracheMenue()
        {
            Console.WriteLine($"\n🌐 Aktuelle Sprache: {settingsManager.User.Language}");
            Console.WriteLine("Verfügbare Sprachen:");
            Console.WriteLine("  (1) de - Deutsch");
            Console.WriteLine("  (2) en - English");
            Console.WriteLine("  (3) es - Español");
            Console.WriteLine("  (4) fr - Français");
            Console.WriteLine("  (5) zh - 中文");
            
            Console.Write("Sprache wählen (1-5): ");
            var input = (Console.ReadLine() ?? string.Empty).Trim();
            
            string[] languages = { "de", "en", "es", "fr", "zh" };
            if (int.TryParse(input, out int langIndex) && langIndex >= 1 && langIndex <= 5)
            {
                settingsManager.User.Language = languages[langIndex - 1];
                settingsManager.Save();
                Console.WriteLine($"✅ Sprache auf {languages[langIndex - 1]} geändert!");
                Console.WriteLine("💡 Neustart erforderlich für vollständige Anwendung.");
            }
            else
            {
                Console.WriteLine("❌ Ungültige Auswahl.");
            }
        }

        /// <summary>
        /// Historie-Einstellungen Menü.
        /// </summary>
        static void ShowHistorieMenue()
        {
            Console.WriteLine($"\n📚 Historie-Einstellungen:");
            Console.WriteLine($"Aktuelle Max-Einträge: {settingsManager.History.MaxEntries}");
            Console.WriteLine($"Auto-Speichern: {(settingsManager.History.AutoSave ? "Ein" : "Aus")}");
            
            Console.WriteLine("\nOptionen:");
            Console.WriteLine("(1) Max-Einträge ändern");
            Console.WriteLine("(2) Auto-Speichern umschalten");
            Console.WriteLine("(3) Zurück");
            
            Console.Write("Auswahl: ");
            var choice = (Console.ReadLine() ?? string.Empty).Trim();
            
            if (choice == "1")
            {
                Console.Write("Neue Max-Einträge (1-10000): ");
                var input = (Console.ReadLine() ?? string.Empty).Trim();
                if (int.TryParse(input, out int maxEntries) && maxEntries >= 1 && maxEntries <= 10000)
                {
                    settingsManager.History.MaxEntries = maxEntries;
                    settingsManager.Save();
                    Console.WriteLine($"✅ Max-Einträge auf {maxEntries} gesetzt!");
                }
                else
                {
                    Console.WriteLine("❌ Ungültige Anzahl.");
                }
            }
            else if (choice == "2")
            {
                settingsManager.History.AutoSave = !settingsManager.History.AutoSave;
                settingsManager.Save();
                Console.WriteLine($"✅ Auto-Speichern: {(settingsManager.History.AutoSave ? "Ein" : "Aus")}");
            }
        }

        /// <summary>
        /// Einstellungen auf Standard zurücksetzen.
        /// </summary>
        static void ResetEinstellungen()
        {
            if (AskYesNo("🔄 Alle Einstellungen auf Standard zurücksetzen?"))
            {
                // Farben zurücksetzen
                SettingsManager.ResetColors();
                
                // Neue Standard-Einstellungen erstellen und speichern
                var defaultSettings = SettingsManager.Load(); // Lädt Standard wenn keine Datei
                File.Delete("config/settings.json"); // Alte Datei löschen
                defaultSettings.Save(); // Neue Standard-Datei erstellen
                
                Console.WriteLine("✅ Einstellungen auf Standard zurückgesetzt!");
                Console.WriteLine("💡 Neustart empfohlen für vollständige Anwendung.");
            }
            else
            {
                Console.WriteLine("❌ Zurücksetzen abgebrochen.");
            }
        }

        /// <summary>
        /// Einstiegspunkt der Anwendung. Zeigt das Hauptmenü an und startet das Mathemenü bei Auswahl.
        /// </summary>
        static void Main()
        {
            var matheMenu = new MatheMenue(historyManager);

            // 🎨 Gespeichertes Theme beim Programmstart anwenden
            Console.WriteLine("🎨 Lade gespeichertes Theme...");
            settingsManager.ApplyCurrentTheme();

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
                        Console.WriteLine("(4) Einstellungen");
                        Console.WriteLine("(5) Beenden");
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
                            ShowEinstellungsMenue();
                        }
                        else if (choice == "5")
                        {
                            break;  // Programm beenden
                        }
                        else
                        {
                            Console.WriteLine("Ungültige Auswahl. Bitte 1–5 wählen.");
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
