// ============================================================================
// Konsolenrechner 2.0 - International Localization System
// ============================================================================
// Copyright © 2025 jirikii. Alle Rechte vorbehalten.
// 
// JSON-basierte 5-Sprachen-Lokalisierung (DE, EN, ES, FR, ZH)
// ============================================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Konsolenrechner2
{
    /// <summary>
    /// Zentrale Lokalisierungsklasse für JSON-basierte Internationalisierung.
    /// </summary>
    public class Sprache
    {
        // Hauptmenü-Texte
        public string HauptmenuTitel { get; set; } = "";
        public Dictionary<string, string> HauptmenuOptionen { get; set; } = new();
        public string HauptmenuPrompt { get; set; } = "";

        // Nachrichten
        public Dictionary<string, string> Nachrichten { get; set; } = new();

        /// <summary>
        /// Lädt Sprachdaten aus einer JSON-Datei.
        /// </summary>
        /// <param name="dateiPfad">Pfad zur JSON-Sprachdatei</param>
        /// <returns>Geladene Sprache-Instanz</returns>
        public static Sprache Lade(string dateiPfad)
        {
            if (!File.Exists(dateiPfad))
                throw new FileNotFoundException($"Sprachdatei nicht gefunden: {dateiPfad}");

            string json = File.ReadAllText(dateiPfad);
            var jsonDoc = JsonDocument.Parse(json);
            var root = jsonDoc.RootElement;

            var sprache = new Sprache();

            // Hauptmenü laden
            if (root.TryGetProperty("Hauptmenue", out var hauptmenu))
            {
                sprache.HauptmenuTitel = hauptmenu.GetProperty("Titel").GetString() ?? "";
                sprache.HauptmenuPrompt = hauptmenu.GetProperty("AuswahlPrompt").GetString() ?? "";
                
                foreach (var option in hauptmenu.GetProperty("Optionen").EnumerateObject())
                {
                    sprache.HauptmenuOptionen[option.Name] = option.Value.GetString() ?? "";
                }
            }

            // Nachrichten laden
            if (root.TryGetProperty("Nachrichten", out var nachrichten))
            {
                foreach (var nachricht in nachrichten.EnumerateObject())
                {
                    sprache.Nachrichten[nachricht.Name] = nachricht.Value.GetString() ?? "";
                }
            }

            return sprache;
        }

        /// <summary>
        /// Hilfsmethode zum Abrufen einer Nachricht mit Fallback.
        /// </summary>
        /// <param name="schluessel">Schlüssel der Nachricht</param>
        /// <param name="fallback">Fallback-Text falls Schlüssel nicht gefunden</param>
        /// <returns>Lokalisierte Nachricht oder Fallback</returns>
        public string GetNachricht(string schluessel, string fallback = "")
        {
            return Nachrichten.TryGetValue(schluessel, out var nachricht) ? nachricht : fallback;
        }
    }
}
