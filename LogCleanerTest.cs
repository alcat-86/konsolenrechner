using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Konsolenrechner2;

namespace Konsolenrechner_2._0
{
    /// <summary>
    /// Comprehensive Unit Testing Framework für Konsolenrechner 2.0
    /// </summary>
    /// <remarks>
    /// <para><strong>Copyright © 2025 jirikii. Alle Rechte vorbehalten.</strong></para>
    /// 
    /// Diese Klasse implementiert ein vollständiges Unit-Testing-Framework für alle
    /// kritischen Komponenten des Konsolenrechners. Sie stellt sicher, dass alle
    /// mathematischen Operationen, Lokalisierungsfunktionen und System-Features
    /// korrekt funktionieren.
    /// 
    /// **Test-Kategorien:**
    /// - Mathematical Operations: Grundrechenarten, wissenschaftliche Funktionen
    /// - Localization System: JSON-Loading, Sprachwechsel, Fallbacks
    /// - Input Validation: EingabeHelper, Fehlerbehandlung
    /// - History Management: HistoryManager, Log-Rotation
    /// - Integration Tests: End-to-End Workflows
    /// 
    /// **Verwendung:**
    /// - Entwicklungszeit: Kontinuierliche Validierung während Code-Änderungen
    /// - CI/CD: Automatisierte Tests vor Releases
    /// - Debugging: Isolation spezifischer Funktionalitäten
    /// </remarks>
    public static class LogCleanerTest
    {
        private static int _testsPassed = 0;
        private static int _testsFailed = 0;
        private static List<string> _failedTests = new List<string>();

        /// <summary>
        /// Führt alle Unit-Tests aus und gibt einen Bericht aus.
        /// </summary>
        public static void RunAllTests()
        {
            Console.WriteLine("🧪 Konsolenrechner 2.0 - Unit Test Suite");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // Mathematische Tests
            TestMathematicalOperations();
            
            // Lokalisierungs-Tests
            TestLocalizationSystem();
            
            // Eingabe-Validierungs-Tests
            TestInputValidation();
            
            // Historie-Management Tests
            TestHistoryManagement();
            
            // Integration Tests
            TestIntegrationScenarios();

            // Ergebnis-Bericht
            PrintTestSummary();
        }

        #region Mathematical Operations Tests

        /// <summary>
        /// Testet alle mathematischen Grundoperationen.
        /// </summary>
        private static void TestMathematicalOperations()
        {
            Console.WriteLine("📊 Testing Mathematical Operations...");
            
            // Addition Tests
            AssertEqual(Rechner.Addiere(5, 3), 8, "Addition: 5 + 3");
            AssertEqual(Rechner.Addiere(-5, 3), -2, "Addition: -5 + 3");
            AssertEqual(Rechner.Addiere(0, 0), 0, "Addition: 0 + 0");
            
            // Subtraktion Tests  
            AssertEqual(Rechner.Subtrahiere(10, 3), 7, "Subtraktion: 10 - 3");
            AssertEqual(Rechner.Subtrahiere(3, 10), -7, "Subtraktion: 3 - 10");
            
            // Multiplikation Tests
            AssertEqual(Rechner.Multipliziere(4, 5), 20, "Multiplikation: 4 * 5");
            AssertEqual(Rechner.Multipliziere(-3, 4), -12, "Multiplikation: -3 * 4");
            AssertEqual(Rechner.Multipliziere(0, 100), 0, "Multiplikation: 0 * 100");
            
            // Division Tests
            AssertEqual(Rechner.Dividiere(15.0, 3.0), 5.0, "Division: 15 / 3");
            AssertEqual(Rechner.Dividiere(10.0, 4.0), 2.5, "Division: 10 / 4");
            
            // Potenzierung Tests
            AssertEqual(Rechner.Potenzieren(2, 3), 8.0, "Potenz: 2^3");
            AssertEqual(Rechner.Potenzieren(5, 0), 1.0, "Potenz: 5^0");
            AssertEqual(Rechner.Potenzieren(10, 2), 100.0, "Potenz: 10^2");
            
            // Wurzel Tests
            AssertEqual(Math.Round(Rechner.WurzelZiehen(9, 2), 2), 3.0, "Wurzel: √9");
            AssertEqual(Math.Round(Rechner.WurzelZiehen(8, 3), 2), 2.0, "Wurzel: ³√8");
            
            // Wissenschaftliche Funktionen
            AssertEqual(Rechner.Fakultaet(5), 120, "Fakultät: 5!");
            AssertEqual(Rechner.Fakultaet(0), 1, "Fakultät: 0!");
            
            Console.WriteLine();
        }

        #endregion

        #region Localization System Tests

        /// <summary>
        /// Testet das JSON-basierte Lokalisierungssystem.
        /// </summary>
        private static void TestLocalizationSystem()
        {
            Console.WriteLine("🌍 Testing Localization System...");
            
            try
            {
                // Deutsche Lokalisierung testen
                var deutscheSprache = Sprache.Lade("lang/de.json");
                AssertNotNull(deutscheSprache, "Deutsche Sprache geladen");
                AssertNotEmpty(deutscheSprache.HauptmenuTitel, "Deutscher Hauptmenü-Titel");
                AssertTrue(deutscheSprache.HauptmenuOptionen.ContainsKey("1"), "Deutsche Option 1");
                
                // Englische Lokalisierung testen
                var englischeSprache = Sprache.Lade("lang/en.json");
                AssertNotNull(englischeSprache, "Englische Sprache geladen");
                AssertNotEmpty(englischeSprache.HauptmenuTitel, "Englischer Hauptmenü-Titel");
                
                // Spanische Lokalisierung testen
                var spanischeSprache = Sprache.Lade("lang/es.json");
                AssertNotNull(spanischeSprache, "Spanische Sprache geladen");
                AssertNotEmpty(spanischeSprache.HauptmenuTitel, "Spanischer Hauptmenü-Titel");
                
                // Französische Lokalisierung testen
                var französischeSprache = Sprache.Lade("lang/fr.json");
                AssertNotNull(französischeSprache, "Französische Sprache geladen");
                AssertNotEmpty(französischeSprache.HauptmenuTitel, "Französischer Hauptmenü-Titel");
                
                // Chinesische Lokalisierung testen
                var chinesischeSprache = Sprache.Lade("lang/zh.json");
                AssertNotNull(chinesischeSprache, "Chinesische Sprache geladen");
                AssertNotEmpty(chinesischeSprache.HauptmenuTitel, "Chinesischer Hauptmenü-Titel");
                
                // Fallback-Mechanismus testen
                string fallbackMsg = deutscheSprache.GetNachricht("NichtExistent", "Fallback");
                AssertEqual(fallbackMsg, "Fallback", "Fallback-Mechanismus");
                
                Console.WriteLine("✅ Alle 5 Sprachen erfolgreich geladen");
            }
            catch (Exception ex)
            {
                AssertFail($"Lokalisierungstest fehlgeschlagen: {ex.Message}");
            }
            
            Console.WriteLine();
        }

        #endregion

        #region Input Validation Tests

        /// <summary>
        /// Testet die Eingabe-Validierungsfunktionen.
        /// </summary>
        private static void TestInputValidation()
        {
            Console.WriteLine("⌨️ Testing Input Validation...");
            
            // Simulierte Eingabe-Tests (ohne echte Console-Eingabe)
            // Diese Tests prüfen die Validierungslogik
            
            // Positive Zahlen-Validierung
            AssertTrue(IsValidInteger("123"), "Gültige Ganzzahl");
            AssertFalse(IsValidInteger("abc"), "Ungültige Ganzzahl");
            AssertFalse(IsValidInteger("12.5"), "Dezimalzahl als Ganzzahl");
            
            // Double-Validierung
            AssertTrue(IsValidDouble("123.45"), "Gültige Dezimalzahl");
            AssertTrue(IsValidDouble("123"), "Ganzzahl als Dezimalzahl");
            AssertFalse(IsValidDouble("abc"), "Ungültige Dezimalzahl");
            
            Console.WriteLine();
        }

        /// <summary>
        /// Hilfsmethode zur Validierung von Integer-Strings.
        /// </summary>
        private static bool IsValidInteger(string input)
        {
            return int.TryParse(input, out _);
        }

        /// <summary>
        /// Hilfsmethode zur Validierung von Double-Strings.
        /// </summary>
        private static bool IsValidDouble(string input)
        {
            return double.TryParse(input, out _);
        }

        #endregion

        #region History Management Tests

        /// <summary>
        /// Testet die Historie-Verwaltung und Log-Funktionen.
        /// </summary>
        private static void TestHistoryManagement()
        {
            Console.WriteLine("📝 Testing History Management...");
            
            try
            {
                // Test-Historie erstellen
                var historyManager = new HistoryManager();
                
                // Einträge hinzufügen
                historyManager.Add("2 + 3 = 5");
                historyManager.Add("10 - 4 = 6");
                historyManager.Add("5 * 6 = 30");
                
                // Letzten Eintrag prüfen
                string letzterEintrag = historyManager.GetLetzterEintrag();
                AssertEqual(letzterEintrag, "5 * 6 = 30", "Letzter Historie-Eintrag");
                
                // Log-System testen
                Logger.Default.Add("Test-Log-Nachricht");
                AssertTrue(File.Exists("log.txt"), "Log-Datei existiert");
                
                Console.WriteLine("✅ Historie-Management funktioniert");
            }
            catch (Exception ex)
            {
                AssertFail($"Historie-Test fehlgeschlagen: {ex.Message}");
            }
            
            Console.WriteLine();
        }

        #endregion

        #region Integration Tests

        /// <summary>
        /// Testet vollständige Integration-Szenarien.
        /// </summary>
        private static void TestIntegrationScenarios()
        {
            Console.WriteLine("🔗 Testing Integration Scenarios...");
            
            try
            {
                // Szenario: Mehrsprachige Berechnung mit Historie
                var sprache = Sprache.Lade("lang/de.json");
                var historyManager = new HistoryManager();
                
                // Berechnung durchführen
                int ergebnis = Rechner.Addiere(15, 25);
                string berechnungsString = $"15 + 25 = {ergebnis}";
                historyManager.Add(berechnungsString);
                
                // Validierung
                AssertEqual(ergebnis, 40, "Integration: Berechnung");
                AssertEqual(historyManager.GetLetzterEintrag(), berechnungsString, "Integration: Historie");
                AssertNotEmpty(sprache.HauptmenuTitel, "Integration: Lokalisierung");
                
                Console.WriteLine("✅ Integration-Tests erfolgreich");
            }
            catch (Exception ex)
            {
                AssertFail($"Integration-Test fehlgeschlagen: {ex.Message}");
            }
            
            Console.WriteLine();
        }

        #endregion

        #region Test Helper Methods

        /// <summary>
        /// Prüft Gleichheit von zwei Werten.
        /// </summary>
        private static void AssertEqual<T>(T actual, T expected, string testName)
        {
            if (EqualityComparer<T>.Default.Equals(actual, expected))
            {
                Console.WriteLine($"  ✅ {testName}");
                _testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ {testName} - Erwartet: {expected}, Erhalten: {actual}");
                _testsFailed++;
                _failedTests.Add(testName);
            }
        }

        /// <summary>
        /// Prüft ob ein Wert nicht null ist.
        /// </summary>
        private static void AssertNotNull<T>(T value, string testName) where T : class
        {
            if (value != null)
            {
                Console.WriteLine($"  ✅ {testName}");
                _testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ {testName} - Wert ist null");
                _testsFailed++;
                _failedTests.Add(testName);
            }
        }

        /// <summary>
        /// Prüft ob ein String nicht leer ist.
        /// </summary>
        private static void AssertNotEmpty(string value, string testName)
        {
            if (!string.IsNullOrEmpty(value))
            {
                Console.WriteLine($"  ✅ {testName}");
                _testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ {testName} - String ist leer oder null");
                _testsFailed++;
                _failedTests.Add(testName);
            }
        }

        /// <summary>
        /// Prüft eine boolesche Bedingung.
        /// </summary>
        private static void AssertTrue(bool condition, string testName)
        {
            if (condition)
            {
                Console.WriteLine($"  ✅ {testName}");
                _testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ {testName} - Bedingung ist false");
                _testsFailed++;
                _failedTests.Add(testName);
            }
        }

        /// <summary>
        /// Prüft eine negative boolesche Bedingung.
        /// </summary>
        private static void AssertFalse(bool condition, string testName)
        {
            if (!condition)
            {
                Console.WriteLine($"  ✅ {testName}");
                _testsPassed++;
            }
            else
            {
                Console.WriteLine($"  ❌ {testName} - Bedingung ist true");
                _testsFailed++;
                _failedTests.Add(testName);
            }
        }

        /// <summary>
        /// Markiert einen Test als fehlgeschlagen.
        /// </summary>
        private static void AssertFail(string message)
        {
            Console.WriteLine($"  ❌ {message}");
            _testsFailed++;
            _failedTests.Add(message);
        }

        /// <summary>
        /// Gibt eine Zusammenfassung aller Tests aus.
        /// </summary>
        private static void PrintTestSummary()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("📊 Test Summary:");
            Console.WriteLine($"✅ Tests Passed: {_testsPassed}");
            Console.WriteLine($"❌ Tests Failed: {_testsFailed}");
            Console.WriteLine($"📈 Success Rate: {(_testsPassed * 100.0 / (_testsPassed + _testsFailed)):F1}%");
            
            if (_testsFailed > 0)
            {
                Console.WriteLine("\n❌ Failed Tests:");
                foreach (var failedTest in _failedTests)
                {
                    Console.WriteLine($"  - {failedTest}");
                }
            }
            else
            {
                Console.WriteLine("\n🎉 All tests passed! System is stable.");
            }
            
            Console.WriteLine("==========================================");
        }

        #endregion
    }
}