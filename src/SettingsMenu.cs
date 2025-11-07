// ============================================================================
// Konsolenrechner 2.0 - Settings Menu Management
// ============================================================================
// Copyright © 2025 jirikii. Alle Rechte vorbehalten.
// 
// V3.0 Feature: Einstellungsmenü-Verwaltung mit Theme-System
// ============================================================================

using System;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Einstellungsmenü-Verwaltungsklasse für den Konsolenrechner 2.0.
    /// </summary>
    public class SettingsMenu
    {
        #region Private Fields
        
        private readonly SettingsManager settingsManager;
        
        #endregion

        #region Constructor
        
        /// <summary>
        /// Initialisiert eine neue SettingsMenu-Instanz.
        /// </summary>
        /// <param name="settingsManager">SettingsManager für Einstellungen</param>
        public SettingsMenu(SettingsManager settingsManager)
        {
            this.settingsManager = settingsManager ?? throw new ArgumentNullException(nameof(settingsManager));
        }
        
        #endregion

        #region Public Methods
        
        /// <summary>
        /// Zeigt das Einstellungsmenü an und verarbeitet Benutzerauswahlen.
        /// </summary>
        public void Show()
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
                    Logger.Default.Add($"Exception in SettingsMenu: {ex}");
                }
            }
        }
        
        #endregion

        #region Private Methods - Theme Menu
        
        /// <summary>
        /// Theme-Wechsel Menü anzeigen und verarbeiten.
        /// </summary>
        private void ShowThemeMenue()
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
        
        #endregion

        #region Private Methods - Other Settings
        
        /// <summary>
        /// Schriftgröße ändern Menü.
        /// </summary>
        private void ShowSchriftgroesseMenue()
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
        /// Sprache ändern Menü.
        /// </summary>
        private void ShowSpracheMenue()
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
        private void ShowHistorieMenue()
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
        private void ResetEinstellungen()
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

        #endregion

        #region Private Helper Methods
        
        /// <summary>
        /// Ja/Nein-Abfrage Hilfsmethode.
        /// </summary>
        /// <param name="prompt">Die Frage</param>
        /// <returns>True wenn Ja</returns>
        private bool AskYesNo(string prompt)
        {
            Console.Write($"{prompt} (j = ja / n = nein): ");
            var input = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            return input.StartsWith("j");
        }
        
        #endregion
    }
}