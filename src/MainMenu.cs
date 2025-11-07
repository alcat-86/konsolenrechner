// ============================================================================
// Konsolenrechner 2.0 - Main Menu Management System
// ============================================================================
// Copyright © 2025 jirikii. Alle Rechte vorbehalten.
// 
// V3.0 Feature: Modulare Hauptmenü-Verwaltung mit Settings-Integration
// ============================================================================

using Konsolenrechner_2._0;
using System;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Hauptmenü-Verwaltungsklasse für den Konsolenrechner 2.0.
    /// </summary>
    /// <remarks>
    /// <para><strong>Copyright © 2025 jirikii. Alle Rechte vorbehalten.</strong></para>
    /// 
    /// Diese Klasse verwaltet das komplette Hauptmenü-System und delegiert
    /// an spezialisierte Menü- und Manager-Klassen.
    /// 
    /// **Architektonische Verantwortlichkeiten:**
    /// - Hauptmenü-Loop und Navigation
    /// - Integration von SettingsManager und HistoryManager
    /// - Delegation an MatheMenue für Berechnungen
    /// - Zentrale Fehlerbehandlung für Menü-Operationen
    /// - Graceful Shutdown Management
    /// 
    /// **Menüstruktur:**
    /// 1. Mathematische Operationen → MatheMenue
    /// 2. Rechenhistorie anzeigen → HistoryManager
    /// 3. Rechenhistorie löschen → HistoryManager mit Confirmation
    /// 4. Sprache wechseln → Sprache-System
    /// 5. Einstellungen → Settings-Menü mit Theme-System
    /// 6. Beenden → Graceful Exit
    /// </remarks>
    public class MainMenu
    {
        #region Private Fields
        
        private readonly HistoryManager historyManager;
        private readonly SettingsManager settingsManager;
        private readonly MatheMenue matheMenu;
        
        #endregion

        #region Constructor
        
        /// <summary>
        /// Initialisiert eine neue MainMenu-Instanz.
        /// </summary>
        /// <param name="historyManager">HistoryManager für Rechenhistorie</param>
        /// <param name="settingsManager">SettingsManager für Einstellungen</param>
        public MainMenu(HistoryManager historyManager, SettingsManager settingsManager)
        {
            this.historyManager = historyManager ?? throw new ArgumentNullException(nameof(historyManager));
            this.settingsManager = settingsManager ?? throw new ArgumentNullException(nameof(settingsManager));
            this.matheMenu = new MatheMenue(historyManager);
        }
        
        #endregion

        #region Public Methods
        
        /// <summary>
        /// Startet das Hauptmenü und verwaltet die Benutzerinteraktion.
        /// </summary>
        /// <returns>True wenn das Programm normal beendet wurde</returns>
        public bool Start()
        {
            // Theme beim Start anwenden
            Console.WriteLine("🎨 Lade gespeichertes Theme...");
            settingsManager.ApplyCurrentTheme();

            try
            {
                while (true)
                {
                    try
                    {
                        ShowMainMenu();
                        var choice = GetUserChoice();

                        if (!ProcessChoice(choice))
                        {
                            // Benutzer hat "Beenden" gewählt
                            break;
                        }
                    }
                    catch (IOException ioEx)
                    {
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
                        Console.WriteLine($"Unerwarteter Fehler im Hauptmenü: {ex.Message}");
                        Logger.Default.Add($"Unbehandelte Exception im Hauptmenü: {ex}");
                    }
                }
                
                return true; // Normales Ende
            }
            catch (Exception fatal)
            {
                Console.WriteLine($"Schwerwiegender Fehler: {fatal.Message}");
                Logger.Default.Add($"Fatal exception in MainMenu: {fatal}");
                return false; // Fehlerhafte Beendigung
            }
        }
        
        #endregion

        #region Private Methods - Menu Display
        
        /// <summary>
        /// Zeigt das Hauptmenü an.
        /// </summary>
        private void ShowMainMenu()
        {
            Console.WriteLine("\nHauptmenü — bitte wähle eine Option:");
            Console.WriteLine("(1) Mathematische Operationen (grundlegende und erweiterte Funktionen)");
            Console.WriteLine("(2) Rechenhistorie anzeigen");
            Console.WriteLine("(3) Rechenhistorie löschen");
            Console.WriteLine("(4) Sprache wechseln");
            Console.WriteLine("(5) Einstellungen");
            Console.WriteLine("(6) Beenden");
            Console.Write("Auswahl: ");
        }
        
        /// <summary>
        /// Holt die Benutzereingabe für die Menüauswahl.
        /// </summary>
        /// <returns>Benutzereingabe als String</returns>
        private string GetUserChoice()
        {
            return (Console.ReadLine() ?? string.Empty).Trim();
        }
        
        #endregion

        #region Private Methods - Choice Processing
        
        /// <summary>
        /// Verarbeitet die Benutzerauswahl.
        /// </summary>
        /// <param name="choice">Benutzerauswahl</param>
        /// <returns>True um im Menü zu bleiben, False zum Beenden</returns>
        private bool ProcessChoice(string choice)
        {
            return choice switch
            {
                "1" => HandleMathOperations(),
                "2" => HandleShowHistory(),
                "3" => HandleDeleteHistory(),
                "4" => HandleChangeLanguage(),
                "5" => HandleSettings(),
                "6" => HandleExit(),
                _ => HandleInvalidChoice()
            };
        }
        
        #endregion

        #region Private Methods - Choice Handlers
        
        /// <summary>
        /// Behandelt Mathematische Operationen.
        /// </summary>
        private bool HandleMathOperations()
        {
            bool weiter = matheMenu.Start();
            return weiter; // Wenn false, dann Programm beenden
        }
        
        /// <summary>
        /// Behandelt Anzeige der Rechenhistorie.
        /// </summary>
        private bool HandleShowHistory()
        {
            historyManager.Anzeigen();
            return true; // Im Menü bleiben
        }
        
        /// <summary>
        /// Behandelt Löschen der Rechenhistorie.
        /// </summary>
        private bool HandleDeleteHistory()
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
            return true; // Im Menü bleiben
        }
        
        /// <summary>
        /// Behandelt Sprachwechsel.
        /// </summary>
        private bool HandleChangeLanguage()
        {
            Console.WriteLine("🌐 Sprachwechsel:");
            Console.WriteLine("Diese Funktion wird über das Einstellungsmenü (Option 5) verwaltet.");
            Console.WriteLine("Dort finden Sie die vollständige Sprachauswahl.");
            return true; // Im Menü bleiben
        }
        
        /// <summary>
        /// Behandelt Einstellungsmenü.
        /// </summary>
        private bool HandleSettings()
        {
            var settingsMenu = new SettingsMenu(settingsManager);
            settingsMenu.Show();
            return true; // Im Menü bleiben
        }
        
        /// <summary>
        /// Behandelt Programm beenden.
        /// </summary>
        private bool HandleExit()
        {
            Console.WriteLine("👋 Auf Wiedersehen!");
            return false; // Programm beenden
        }
        
        /// <summary>
        /// Behandelt ungültige Eingaben.
        /// </summary>
        private bool HandleInvalidChoice()
        {
            Console.WriteLine("Ungültige Auswahl. Bitte 1–6 wählen.");
            return true; // Im Menü bleiben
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
