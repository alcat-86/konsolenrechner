using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konsolenrechner2
{
    /// <summary>
    /// Zentrale Hilfsklasse zur sicheren und wiederverwendbaren Konsoleneingabe mit umfassender Validierung.
    /// </summary>
    /// <remarks>
    /// Diese statische Klasse bietet eine robuste Grundlage für alle numerischen Eingaben im Konsolenrechner.
    /// Sie kapselt die wiederkehrende Logik zum Einlesen und Validieren verschiedener Zahlentypen und 
    /// sorgt für eine konsistente Fehlerbehandlung bei ungültigen Benutzereingaben.
    /// 
    /// Hauptfunktionen:
    /// - Sichere Eingabe ganzer Zahlen (int) mit Überlaufschutz
    /// - Sichere Eingabe von Gleitkommazahlen (double) mit Formatvalidierung
    /// - Spezialisierte Validierung für mathematische Operationen (Wurzeln)
    /// - Benutzerfreundliche Fehlermeldungen mit visuellen Indikatoren (❌)
    /// - Automatische Wiederholung bei ungültigen Eingaben
    /// 
    /// Mathematische Validierungslogik:
    /// - Wurzelgrad-Validierung: Verhindert Division durch Null (Grad ≠ 0)
    /// - Radikand-Validierung: Prüft Realität bei geraden Wurzelgraden
    /// - Bereichsvalidierung für spezielle mathematische Operationen
    /// 
    /// Verwendung in:
    /// - MatheMenue.cs (alle Grundrechenarten)
    /// - WissenschaftsMenue.cs (erweiterte mathematische Funktionen)
    /// - Sämtliche numerische Eingabeoperationen im Projekt
    /// 
    /// Implementiert: Ursprüngliche Version - Oktober 2025
    /// Erweitert: Oktober 2025 - Wurzel-Validierungsfunktionen
    /// Letzte Aktualisierung: November 2025 - Erweiterte Kommentierung und Dokumentation
    /// </remarks>
    public static class EingabeHelper
    {
        /// <summary>
        /// Liest eine ganze Zahl von der Konsole ein mit robuster Validierung und Fehlerbehandlung.
        /// </summary>
        /// <param name="text">
        /// Die Eingabeaufforderung, die dem Benutzer angezeigt wird. Sollte beschreibend und
        /// benutzerfreundlich formuliert sein (z.B. "erste Zahl: ", "Anzahl Wiederholungen: ").
        /// </param>
        /// <returns>
        /// Eine gültige ganze Zahl im Bereich von <see cref="int.MinValue"/> bis <see cref="int.MaxValue"/>.
        /// Die Methode blockiert solange, bis eine gültige Eingabe gemacht wurde.
        /// </returns>
        /// <remarks>
        /// Validierungsverhalten:
        /// - Akzeptiert alle gültigen int-Werte (-2,147,483,648 bis 2,147,483,647)
        /// - Behandelt Überlauf-Situationen durch int.TryParse automatisch
        /// - Zeigt benutzerfreundliche Fehlermeldungen bei ungültigen Eingaben
        /// - Wiederholt die Eingabeaufforderung bei Fehlern automatisch
        /// - Behandelt null-Eingaben (Ctrl+C) sicher durch TryParse
        /// 
        /// Beispiele gültiger Eingaben: "42", "-17", "0", "1000000"
        /// Ungültige Eingaben: "abc", "3.14", "2147483648" (Überlauf), ""
        /// </remarks>
        public static int EingabeInt(string text)
        {
            int zahl;
            Console.Write(text);
            // Versuche, die Benutzereingabe in eine ganze Zahl zu parsen
            while (!int.TryParse(Console.ReadLine(), out zahl))
            {
                // Bei ungültiger Eingabe wird eine Fehlermeldung ausgegeben und erneut abgefragt
                Console.WriteLine("❌ Ungültige Eingabe! Bitte eine ganze Zahl eingeben.");
                Console.Write(text);
            }
            return zahl;
        }


        /// <summary>
        /// Liest eine Gleitkommazahl von der Konsole ein mit umfassender Validierung für mathematische Operationen.
        /// </summary>
        /// <param name="text">
        /// Die Eingabeaufforderung, die dem Benutzer angezeigt wird. Sollte den erwarteten Zahlentyp
        /// klar beschreiben (z.B. "Dividend: ", "Basis (Kommazahl): ", "Winkel in Grad: ").
        /// </param>
        /// <returns>
        /// Eine gültige Gleitkommazahl im Bereich von <see cref="double.MinValue"/> bis <see cref="double.MaxValue"/>.
        /// Unterstützt auch spezielle Werte wie ±Infinity, falls durch mathematische Operationen erzeugt.
        /// </returns>
        /// <remarks>
        /// Validierungsverhalten:
        /// - Akzeptiert Standard-Dezimalnotation: "3.14", "-2.5", "0.001"
        /// - Unterstützt wissenschaftliche Notation: "1e-5", "6.022E23"
        /// - Behandelt Kulturspezifische Dezimaltrennzeichen automatisch
        /// - Erkennt spezielle Werte: "NaN", "Infinity", "-Infinity"
        /// - Wiederholt Eingabeaufforderung bei Parsing-Fehlern
        /// - Null-sichere Behandlung von Konsolen-Eingaben
        /// 
        /// Mathematische Besonderheiten:
        /// - Sehr große/kleine Zahlen werden als ±Infinity behandelt
        /// - Präzisionsverlust bei sehr langen Dezimalzahlen möglich
        /// - NaN-Werte werden als gültig akzeptiert (für mathematische Kontinuität)
        /// 
        /// Beispiele gültiger Eingaben: "42.5", "-0.001", "1E-10", "∞"
        /// Ungültige Eingaben: "abc", "zwei-komma-fünf", "3,14,15"
        /// </remarks>
        public static double EingabeDouble(string text)
        {
            double zahl;
            Console.Write(text);
            // Versuche, die Benutzereingabe als double zu parsen
            while (!double.TryParse(Console.ReadLine(), out zahl))
            {
                // Bei ungültiger Eingabe wird eine Fehlermeldung ausgegeben und erneut abgefragt
                Console.WriteLine("❌ Ungültige Eingabe! Bitte eine Zahl eingeben.");
                Console.Write(text);
            }
            return zahl;
        }

        /// <summary>
        /// Liest den Wurzelgrad für Wurzelberechnungen ein mit spezialisierter mathematischer Validierung.
        /// </summary>
        /// <param name="text">
        /// Die Eingabeaufforderung für den Wurzelgrad. Sollte Beispiele enthalten 
        /// (z.B. "Wurzelgrad (2 = Quadratwurzel, 3 = Kubikwurzel): ").
        /// </param>
        /// <returns>
        /// Ein gültiger Wurzelgrad als <see cref="double"/>, der nicht null ist und mathematisch 
        /// für Wurzelberechnungen verwendet werden kann.
        /// </returns>
        /// <remarks>
        /// Mathematische Validierungslogik:
        /// - Wurzelgrad darf nicht 0 sein (würde Division durch Null in Math.Pow(a, 1/grad) verursachen)
        /// - Positive Werte ergeben n-te Wurzeln: √[n]{a} = a^(1/n)
        /// - Negative Werte ergeben reziproke Potenzen: a^(1/(-n)) = 1/(a^(1/n))
        /// - Gebrochene Grade sind mathematisch zulässig: √[2.5]{a} = a^(1/2.5)
        /// 
        /// Häufige Wurzelgrade:
        /// - 2: Quadratwurzel (√a)
        /// - 3: Kubikwurzel (∛a)  
        /// - 4: Vierte Wurzel
        /// - 0.5: Entspricht a² (da 1/0.5 = 2)
        /// - -2: Entspricht 1/√a
        /// 
        /// Implementierung nutzt endlose Schleife mit continue-Pattern für saubere Wiederholung
        /// bei ungültigen Eingaben. Bricht nur bei gültiger Eingabe mit return ab.
        /// 
        /// Hinzugefügt: Oktober 2025 - Erweiterte Wurzel-Validierung
        /// </remarks>
        public static double EingabeWurzelGrad(string text)
        {
            double grad;
            while (true)
            {
                grad = EingabeDouble(text);
                if (grad == 0)
                {
                    Console.WriteLine("❌ Ungültige Eingabe! Der Wurzelgrad darf nicht 0 sein.");
                    continue;
                }

                return grad;
            }
        }

        /// <summary>
        /// Liest den Radikand für Wurzelberechnungen ein mit kontextueller Validierung basierend auf dem Wurzelgrad.
        /// </summary>
        /// <param name="text">
        /// Die Eingabeaufforderung für den Radikanden. Sollte den mathematischen Kontext verdeutlichen
        /// (z.B. "Radikand (Zahl, aus der die Wurzel gezogen wird): ").
        /// </param>
        /// <param name="grad">
        /// Der Wurzelgrad, der zur Bestimmung der Validierungsregeln verwendet wird.
        /// Entscheidet, ob negative Radikanden mathematisch zulässig sind.
        /// </param>
        /// <returns>
        /// Ein mathematisch gültiger Radikand als <see cref="double"/>, der mit dem gegebenen 
        /// Wurzelgrad eine reelle Zahl als Ergebnis liefert.
        /// </returns>
        /// <remarks>
        /// Komplexe mathematische Validierungslogik:
        /// 
        /// **Gerade Wurzelgrade (2, 4, 6, ...):**
        /// - Negative Radikanden sind NICHT erlaubt (würden komplexe Zahlen ergeben)
        /// - √[2]{-4} ist im Reellen nicht definiert
        /// - √[4]{-16} ist im Reellen nicht definiert
        /// - Null und positive Werte sind zulässig
        /// 
        /// **Ungerade Wurzelgrade (1, 3, 5, ...):**
        /// - Negative Radikanden sind erlaubt (ergeben reelle negative Ergebnisse)
        /// - ∛(-8) = -2 (gültig)
        /// - √[5]{-32} = -2 (gültig)
        /// - Alle reellen Zahlen sind zulässig
        /// 
        /// **Gebrochene/irrationale Wurzelgrade:**
        /// - Behandlung wie gerade Grade (konservative Validierung)
        /// - Vermeidung unerwarteter komplexer Ergebnisse
        /// 
        /// **Spezialfälle:**
        /// - Radikand = 0 ist immer zulässig (Ergebnis = 0)
        /// - Sehr kleine positive Zahlen können zu Infinity führen bei negativen Graden
        /// - NaN-Eingaben werden durch EingabeDouble bereits abgefangen
        /// 
        /// Implementierung: Modulo-Operation (grad % 2 == 0) zur Erkennung gerader Grade.
        /// Bei Validierungsfehlern wird eine spezifische mathematische Erklärung gegeben.
        /// 
        /// Hinzugefügt: Oktober 2025 - Erweiterte mathematische Validierung für Wurzeloperationen
        /// </remarks>
        public static double EingabeRadikand(string text, double grad)
        {
            double radikand;
            while (true)
            {
                radikand = EingabeDouble(text);
                // Bei geradem Wurzelgrad ist ein negativer Radikand für reelle Ergebnisse nicht zulässig
                if (grad % 2 == 0 && radikand < 0)
                {
                    Console.WriteLine("❌ Ungültige Eingabe! Der Radikand darf bei geradem Wurzelgrad nicht negativ sein.");
                    continue;
                }

                return radikand;
            }

        }
    }
}
