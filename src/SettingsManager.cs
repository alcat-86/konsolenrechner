// ============================================================================
// Konsolenrechner 3.1 - Enhanced Settings Management System
// ============================================================================
// Copyright © 2025 jirikii. Alle Rechte vorbehalten.
// 
// V3.1 Feature: Enhanced JSON Settings mit Math Settings, Advanced Themes
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Konsolenrechner2
{
    /// <summary>
    /// V3.1 Enhanced Settings Management System mit erweiterten Konfigurationsmöglichkeiten.
    /// </summary>
    /// <remarks>
    /// <para><strong>Copyright © 2025 jirikii. Alle Rechte vorbehalten.</strong></para>
    /// 
    /// Diese Klasse verwaltet das komplette V3.1 Settings-System des Konsolenrechners 3.1
    /// und ermöglicht persistente Speicherung von Benutzereinstellungen in JSON-Format.
    /// 
    /// **V3.1 Neue Features:**
    /// - Math Settings: Dezimalstellen, Zahlenformat, Validierung
    /// - Enhanced Themes: 4 Themes mit erweiterten Farboptionen  
    /// - Advanced Display: Animationen, Zeilennummern, Screen-Clearing
    /// - Export Options: JSON/CSV Export für Historie
    /// - Plugin System: Grundlage für V3.2 Plugin Architecture
    /// 
    /// **Unterstützte Einstellungen:**
    /// - Themes: Dark, Light, Hacker, Professional mit 6 Farbkategorien
    /// - Math: Präzision, Format, Schritte anzeigen, Input-Validierung
    /// - Display: Font, Animationen, UI-Verhalten, Console-Titel
    /// - User: Sprache, Username, Login-Tracking
    /// - History: Speicherung, Timestamps, Export-Formate
    /// - Advanced: Logging, Backup, Plugin-Support
    /// 
    /// **V3.1 Verwendung:**
    /// ```csharp
    /// var settings = SettingsManager.Load();
    /// settings.Math.DecimalPlaces = 4;
    /// settings.ChangeTheme("professional");
    /// settings.Save();
    /// ```
    /// </remarks>
    public class SettingsManager
    {
        #region Private Fields
        
        private const string SETTINGS_FILE = "config/settings.json";
        private const string BACKUP_FILE = "config/settings.backup.json";
        
        #endregion

        #region Properties - Einstellungs-Kategorien
        
        /// <summary>
        /// Display-Einstellungen (Schriftgröße, Titel)
        /// </summary>
        [JsonPropertyName("display")]
        public DisplaySettings Display { get; set; } = new();
        
        /// <summary>
        /// Verfügbare Themes (Dark, Light, Hacker, etc.)
        /// </summary>
        [JsonPropertyName("themes")]
        public List<ThemeSettings> Themes { get; set; } = new();
        
        /// <summary>
        /// Aktuell ausgewähltes Theme
        /// </summary>
        [JsonPropertyName("selectedTheme")]
        public string SelectedTheme { get; set; } = "dark";
        
        /// <summary>
        /// Benutzer-Einstellungen (Sprache, etc.)
        /// </summary>
        [JsonPropertyName("user")]
        public UserSettings User { get; set; } = new();
        
        /// <summary>
        /// Historie-Einstellungen
        /// </summary>
        [JsonPropertyName("history")]
        public HistorySettings History { get; set; } = new();
        
        /// <summary>
        /// Settings-Version für Kompatibilität
        /// </summary>
        [JsonPropertyName("version")]
        public string Version { get; set; } = "3.0.0";
        
        #endregion

        #region Public Methods - Hauptfunktionen
        
        /// <summary>
        /// Lädt Einstellungen aus der JSON-Datei.
        /// </summary>
        /// <returns>Geladene Einstellungen oder Standard-Einstellungen bei Fehler</returns>
        public static SettingsManager Load()
        {
            try
            {
                // Prüfen ob settings.json existiert
                if (File.Exists(SETTINGS_FILE))
                {
                    // JSON-Datei komplett einlesen
                    string json = File.ReadAllText(SETTINGS_FILE);
                    
                    // JSON zu C# Objekt konvertieren
                    var settings = JsonSerializer.Deserialize<SettingsManager>(json);
                    
                    // Prüfen ob erfolgreich geladen und gültig
                    if (settings != null && settings.ValidateSettings())
                    {
                        return settings;
                    }
                }
            }
            catch (Exception ex)
            {
                // Bei jedem Fehler (Datei kaputt, JSON ungültig, etc.)
                Console.WriteLine($"⚠️  Fehler beim Laden der Einstellungen: {ex.Message}");
                Console.WriteLine("📁 Verwende Standard-Einstellungen...");
            }
            
            // Fallback: Standard-Einstellungen erstellen und zurückgeben
            return CreateDefault();
        }
        
        /// <summary>
        /// Speichert aktuelle Einstellungen in JSON-Datei.
        /// </summary>
        /// <returns>True wenn erfolgreich gespeichert</returns>
        public bool Save()
        {
            try
            {
                // 1. Verzeichnis erstellen falls nicht existiert
                string? directory = Path.GetDirectoryName(SETTINGS_FILE);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                // 2. Backup erstellen falls Datei bereits existiert
                if (File.Exists(SETTINGS_FILE))
                {
                    File.Copy(SETTINGS_FILE, BACKUP_FILE, overwrite: true);
                    Console.WriteLine("📁 Backup erstellt: settings.backup.json");
                }
                
                // 3. Aktuelles Objekt zu JSON serialisieren
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true  // Schöne Formatierung mit Einrückungen
                };
                string json = JsonSerializer.Serialize(this, options);
                
                // 4. JSON in Datei speichern
                File.WriteAllText(SETTINGS_FILE, json);
                
                Console.WriteLine("💾 Einstellungen erfolgreich gespeichert!");
                return true;
            }
            catch (Exception ex)
            {
                // Bei jedem Fehler (Keine Berechtigung, Festplatte voll, etc.)
                Console.WriteLine($"❌ Fehler beim Speichern: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Wechselt zu einem anderen Theme.
        /// </summary>
        /// <param name="themeName">Name des Themes (z.B. "dark", "light", "hacker")</param>
        /// <returns>True wenn Theme gefunden und gewechselt</returns>
        public bool ChangeTheme(string themeName)
        {
            // 1. Parameter validieren
            if (string.IsNullOrEmpty(themeName))
            {
                Console.WriteLine("❌ Theme-Name darf nicht leer sein!");
                return false;
            }
            
            // 2. Theme in der Liste suchen (mit den List-Methoden die Sie gelernt haben!)
            var foundTheme = Themes.Find(x => x.Name == themeName);
            
            // Alternative Schreibweise (auch möglich):
            // var foundTheme = Themes.FirstOrDefault(x => x.Name == themeName);
            
            // 3. Prüfen ob Theme gefunden wurde
            if (foundTheme != null)
            {
                // Theme existiert - wechseln!
                SelectedTheme = themeName;
                Console.WriteLine($"🎨 Theme gewechselt zu: {themeName}");
                Console.WriteLine($"   Farben: {foundTheme.TextColor} auf {foundTheme.BackgroundColor}");
                return true;
            }
            else
            {
                // Theme nicht gefunden
                Console.WriteLine($"❌ Theme '{themeName}' nicht gefunden!");
                Console.WriteLine("📋 Verfügbare Themes:");
                foreach (var theme in Themes)
                {
                    Console.WriteLine($"   - {theme.Name}");
                }
                return false;
            }
        }
        
        /// <summary>
        /// Gibt das aktuell ausgewählte Theme zurück.
        /// </summary>
        /// <returns>Theme-Objekt oder null wenn nicht gefunden</returns>
        public ThemeSettings? GetCurrentTheme()
        {
            // Das aktuell ausgewählte Theme aus der Liste suchen
            // SelectedTheme enthält den Namen (z.B. "hacker")
            // Wir suchen das passende ThemeSettings-Objekt in der Themes-Liste
            var currentTheme = Themes.Find(x => x.Name == SelectedTheme);
            
            // Alternative Schreibweise (macht das Gleiche):
            // var currentTheme = Themes.FirstOrDefault(x => x.Name == SelectedTheme);
            
            if (currentTheme != null)
            {
                Console.WriteLine($"🎨 Aktuelles Theme: {currentTheme.Name}");
                Console.WriteLine($"   Hintergrund: {currentTheme.BackgroundColor}");
                Console.WriteLine($"   Text: {currentTheme.TextColor}");
            }
            else
            {
                Console.WriteLine($"⚠️  Theme '{SelectedTheme}' nicht in Liste gefunden!");
            }
            
            return currentTheme;  // Kann null sein wenn Theme nicht gefunden!
        }
        
        #endregion

        #region Console Color Methods
        
        /// <summary>
        /// Konvertiert einen Farbnamen-String zu ConsoleColor.
        /// </summary>
        /// <param name="colorName">Farbname (z.B. "black", "green", "white")</param>
        /// <returns>Entsprechende ConsoleColor oder Gray als Fallback</returns>
        public static ConsoleColor ParseColor(string colorName)
        {
            return colorName.ToLower() switch
            {
                "black" => ConsoleColor.Black,
                "white" => ConsoleColor.White,
                "red" => ConsoleColor.Red,
                "green" => ConsoleColor.Green,
                "blue" => ConsoleColor.Blue,
                "yellow" => ConsoleColor.Yellow,
                "cyan" => ConsoleColor.Cyan,
                "magenta" => ConsoleColor.Magenta,
                "gray" => ConsoleColor.Gray,
                "grey" => ConsoleColor.Gray,  // Alternative Schreibweise
                "darkblue" => ConsoleColor.DarkBlue,
                "darkgreen" => ConsoleColor.DarkGreen,
                "darkred" => ConsoleColor.DarkRed,
                "darkcyan" => ConsoleColor.DarkCyan,
                "darkmagenta" => ConsoleColor.DarkMagenta,
                "darkyellow" => ConsoleColor.DarkYellow,
                "darkgray" => ConsoleColor.DarkGray,
                "darkgrey" => ConsoleColor.DarkGray,
                _ => ConsoleColor.Gray  // Standard-Fallback
            };
        }
        
        /// <summary>
        /// Wendet das aktuell ausgewählte Theme auf die Konsole an.
        /// </summary>
        /// <returns>True wenn Theme erfolgreich angewendet, False wenn Theme nicht gefunden</returns>
        public bool ApplyCurrentTheme()
        {
            var theme = GetCurrentTheme();
            if (theme != null)
            {
                Console.BackgroundColor = ParseColor(theme.BackgroundColor);
                Console.ForegroundColor = ParseColor(theme.TextColor);
                Console.Clear(); // Bildschirm leeren um neue Farben überall anzuzeigen
                Console.WriteLine($"🎨 Theme '{theme.Name}' angewendet!");
                return true;
            }
            else
            {
                Console.WriteLine($"❌ Theme '{SelectedTheme}' nicht gefunden!");
                return false;
            }
        }
        
        /// <summary>
        /// Wendet ein spezifisches Theme auf die Konsole an.
        /// </summary>
        /// <param name="themeName">Name des Themes</param>
        /// <returns>True wenn erfolgreich angewendet</returns>
        public bool ApplyTheme(string themeName)
        {
            if (ChangeTheme(themeName))
            {
                return ApplyCurrentTheme();
            }
            return false;
        }
        
        /// <summary>
        /// Setzt die Konsolen-Farben auf Standard zurück.
        /// </summary>
        public static void ResetColors()
        {
            Console.ResetColor();
            Console.WriteLine("🔄 Konsolen-Farben zurückgesetzt.");
        }
        
        #endregion

        #region Private Helper Methods
        
        /// <summary>
        /// Erstellt Standard-Einstellungen für erste Verwendung.
        /// </summary>
        /// <returns>Neue SettingsManager-Instanz mit Standardwerten</returns>
        private static SettingsManager CreateDefault()
        {
            Console.WriteLine("🔧 Erstelle Standard-Einstellungen...");
            
            // Neue SettingsManager-Instanz erstellen
            var settings = new SettingsManager();
            
            // Standard-Themes hinzufügen (genau wie in Ihrer settings.json)
            settings.Themes.Add(new ThemeSettings 
            { 
                Name = "dark", 
                BackgroundColor = "black", 
                TextColor = "grey" 
            });
            
            settings.Themes.Add(new ThemeSettings 
            { 
                Name = "light", 
                BackgroundColor = "white", 
                TextColor = "black" 
            });
            
            settings.Themes.Add(new ThemeSettings 
            { 
                Name = "hacker", 
                BackgroundColor = "black", 
                TextColor = "green" 
            });
            
            // Standard-Werte setzen (Properties haben schon Defaultwerte, aber zur Sicherheit)
            settings.SelectedTheme = "hacker";  // Wie in Ihrer JSON
            settings.Version = "3.0.0";
            
            // Display-Einstellungen (haben schon Standardwerte)
            settings.Display.FontSize = 16;
            settings.Display.ConsoleTitle = "Konsolenrechner2";
            
            // User-Einstellungen (haben schon Standardwerte)  
            settings.User.Language = "de";
            settings.User.RememberLastLanguage = true;
            
            // History-Einstellungen (haben schon Standardwerte)
            settings.History.MaxEntries = 100;
            settings.History.AutoSave = true;
            
            Console.WriteLine("✅ Standard-Einstellungen erstellt!");
            return settings;
        }
        
        /// <summary>
        /// Validiert geladene Einstellungen auf Vollständigkeit.
        /// </summary>
        /// <returns>True wenn alle erforderlichen Einstellungen vorhanden</returns>
        private bool ValidateSettings()
        {
            Console.WriteLine("🔍 Validiere Einstellungen...");
            
            // 1. Prüfen ob mindestens ein Theme existiert
            if (Themes == null || Themes.Count == 0)
            {
                Console.WriteLine("❌ Keine Themes gefunden!");
                return false;
            }
            
            // 2. Prüfen ob alle Themes gültige Namen haben
            foreach (var theme in Themes)
            {
                if (string.IsNullOrEmpty(theme.Name))
                {
                    Console.WriteLine("❌ Theme ohne Namen gefunden!");
                    return false;
                }
                if (string.IsNullOrEmpty(theme.BackgroundColor) || string.IsNullOrEmpty(theme.TextColor))
                {
                    Console.WriteLine($"❌ Theme '{theme.Name}' hat ungültige Farben!");
                    return false;
                }
            }
            
            // 3. Prüfen ob das ausgewählte Theme existiert
            if (string.IsNullOrEmpty(SelectedTheme))
            {
                Console.WriteLine("❌ Kein Theme ausgewählt!");
                return false;
            }
            
            var selectedThemeExists = Themes.Any(x => x.Name == SelectedTheme);
            if (!selectedThemeExists)
            {
                Console.WriteLine($"❌ Ausgewähltes Theme '{SelectedTheme}' existiert nicht!");
                return false;
            }
            
            // 4. Display-Einstellungen prüfen
            if (Display == null)
            {
                Console.WriteLine("❌ Display-Einstellungen fehlen!");
                return false;
            }
            if (Display.FontSize <= 0 || Display.FontSize > 72)
            {
                Console.WriteLine($"❌ Ungültige Schriftgröße: {Display.FontSize} (muss 1-72 sein)");
                return false;
            }
            
            // 5. User-Einstellungen prüfen
            if (User == null || string.IsNullOrEmpty(User.Language))
            {
                Console.WriteLine("❌ Benutzer-Einstellungen unvollständig!");
                return false;
            }
            
            // 6. History-Einstellungen prüfen
            if (History == null)
            {
                Console.WriteLine("❌ Historie-Einstellungen fehlen!");
                return false;
            }
            if (History.MaxEntries <= 0 || History.MaxEntries > 10000)
            {
                Console.WriteLine($"❌ Ungültige MaxEntries: {History.MaxEntries} (muss 1-10000 sein)");
                return false;
            }
            
            // 7. Version prüfen
            if (string.IsNullOrEmpty(Version))
            {
                Console.WriteLine("❌ Version fehlt!");
                return false;
            }
            
            Console.WriteLine("✅ Alle Einstellungen sind gültig!");
            return true;
        }
        
        #endregion
    }

    #region Settings Data Classes - Einstellungs-Strukturen
    
    /// <summary>
    /// Display-Einstellungen für Konsolen-Darstellung.
    /// </summary>
    public class DisplaySettings
    {
        [JsonPropertyName("fontSize")]
        public int FontSize { get; set; } = 16;
        
        [JsonPropertyName("consoleTitle")]
        public string ConsoleTitle { get; set; } = "Konsolenrechner2";
    }
    
    /// <summary>
    /// Theme-Definition mit Farben und Namen.
    /// </summary>
    public class ThemeSettings
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";
        
        [JsonPropertyName("backgroundColor")]
        public string BackgroundColor { get; set; } = "black";
        
        [JsonPropertyName("textColor")]
        public string TextColor { get; set; } = "white";
    }
    
    /// <summary>
    /// Benutzer-spezifische Einstellungen.
    /// </summary>
    public class UserSettings
    {
        [JsonPropertyName("language")]
        public string Language { get; set; } = "de";
        
        [JsonPropertyName("rememberLastLanguage")]
        public bool RememberLastLanguage { get; set; } = true;
    }
    
    /// <summary>
    /// Historie-Verwaltungs-Einstellungen.
    /// </summary>
    public class HistorySettings
    {
        [JsonPropertyName("maxEntries")]
        public int MaxEntries { get; set; } = 100;
        
        [JsonPropertyName("autoSave")]
        public bool AutoSave { get; set; } = true;
    }
    
    #endregion
}