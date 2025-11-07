// ============================================================================
// Konsolenrechner 2.0 - Mathematical Operations Core
// ============================================================================
// Copyright © 2025 jirikii. Alle Rechte vorbehalten.
// ============================================================================

using System;

namespace Konsolenrechner2
{
    /// <summary>
    /// Zentrale Berechnungsklasse für alle mathematischen Operationen des Konsolenrechners.
    /// </summary>
    /// <remarks>
    /// Diese statische Klasse bildet das mathematische Herzstück der Anwendung und implementiert
    /// alle verfügbaren Rechenoperationen. Sie ist bewusst zustandslos gehalten, um eine
    /// einfache und zuverlässige Nutzung aus verschiedenen Menüklassen zu ermöglichen.
    /// 
    /// **Funktionsgruppen:**
    /// 
    /// 1. **Grundrechenarten** (Integer-basiert für exakte Ergebnisse):
    ///    - Addition, Subtraktion, Multiplikation
    ///    - Division (Double-basiert für Dezimalergebnisse)
    ///    - Potenzierung mit ganzzahligen Exponenten
    /// 
    /// 2. **Erweiterte Operationen**:
    ///    - Wurzelziehen mit validierter Eingabe und Fehlerbehandlung
    ///    - Fakultätsberechnung für kombinatorische Operationen
    /// 
    /// 3. **Wissenschaftliche Funktionen**:
    ///    - Trigonometrie (Sin, Cos, Tan) mit Grad-zu-Radiant-Konvertierung
    ///    - Logarithmen (natürlich und zur Basis 10)
    ///    - Prozentrechnung für alltägliche Berechnungen
    /// 
    /// **Design-Prinzipien:**
    /// - Statische Methoden für einfache Verwendung ohne Instantiierung
    /// - Klare Trennung zwischen Integer- und Double-Operationen
    /// - Robuste Fehlerbehandlung mit NaN-Rückgaben bei ungültigen Eingaben
    /// - Konsistente Parameter-Benennung (a, b für Operanden; grad für Winkel)
    /// - Ausführliche XML-Dokumentation für alle öffentlichen Methoden
    /// 
    /// **Integration im Projekt:**
    /// - Wird von MatheMenue.cs für Grundoperationen verwendet
    /// - Wird von WissenschaftsMenue.cs für erweiterte Funktionen genutzt
    /// - Ergebnisse werden automatisch in HistoryManager protokolliert
    /// - Fehlerfälle werden über Logger.Default protokolliert
    /// 
    /// **Mathematische Besonderheiten:**
    /// - Wurzelziehen implementiert Realitätsprüfung (gerade Wurzeln negativer Zahlen)
    /// - Trigonometrische Funktionen arbeiten mit Grad (benutzerfreundlicher als Radiant)
    /// - Division durch Null wird gemäß IEEE-754 Standard behandelt (±Infinity)
    /// - Fakultät ist auf long begrenzt (praktische Obergrenze bei ~20!)
    /// 
    /// Ursprüngliche Implementierung: Oktober 2025
    /// Erweitert um wissenschaftliche Funktionen: Oktober 2025  
    /// Wurzel-Validierung hinzugefügt: Oktober 2025
    /// Letzte Aktualisierung: November 2025 - Umfassende Dokumentation
    /// </remarks>
    public static class Rechner
    {
        // === Grundoperationen ===
        /// <summary>
        /// Addiert zwei ganze Zahlen.
        /// </summary>
        /// <param name="a">Erster Summand.</param>
        /// <param name="b">Zweiter Summand.</param>
        /// <returns>Die Summe von <paramref name="a"/> und <paramref name="b"/>.</returns>
        public static int Addiere(int a, int b) => a + b;

        /// <summary>
        /// Subtrahiert zwei ganze Zahlen (a - b).
        /// </summary>
        /// <param name="a">Minuend.</param>
        /// <param name="b">Subtrahend.</param>
        /// <returns>Die Differenz <paramref name="a"/> - <paramref name="b"/>.</returns>
        public static int Subtrahiere(int a, int b) => a - b;

        /// <summary>
        /// Multipliziert zwei ganze Zahlen.
        /// </summary>
        /// <param name="a">Erster Faktor.</param>
        /// <param name="b">Zweiter Faktor.</param>
        /// <returns>Das Produkt von <paramref name="a"/> und <paramref name="b"/>.</returns>
        public static int Multipliziere(int a, int b) => a * b;

        /// <summary>
        /// Dividiert zwei Gleitkommazahlen (a / b).
        /// </summary>
        /// <param name="a">Dividend.</param>
        /// <param name="b">Divisor.</param>
        /// <returns>Das Ergebnis der Division. Bei <paramref name="b"/> == 0 wird das Verhalten gemäß IEEE‑754 zurückgegeben (Infinity oder NaN).</returns>
        public static double Dividiere(double a, double b) => a / b;

        /// <summary>
        /// Berechnet <paramref name="a"/> hoch <paramref name="b"/>.
        /// </summary>
        /// <param name="a">Basis (ganze Zahl).</param>
        /// <param name="b">Exponent (ganze Zahl).</param>
        /// <returns>Das Ergebnis von <see cref="Math.Pow(double,double)"/> als <see cref="double"/>.</returns>
        public static double Potenzieren(int a, int b) => Math.Pow(a, b);

        // === Wurzelziehen ===
        /// <summary>
        /// Zieht die <paramref name="b"/>-te Wurzel aus <paramref name="a"/>.
        /// </summary>
        /// <param name="a">Radikand (Zahl, aus der die Wurzel gezogen wird).</param>
        /// <param name="b">Wurzelgrad. Erwartet in der Praxis einen ganzzahligen Wert; ist <c>0</c> nicht erlaubt.</param>
        /// <returns>Die <paramref name="b"/>-te Wurzel von <paramref name="a"/> oder <see cref="double.NaN"/> bei ungültigen Eingaben.</returns>
        /// <remarks>
        /// - Wenn <paramref name="b"/> == 0 wird <see cref="double.NaN"/> zurückgegeben und eine Fehlermeldung auf der Konsole ausgegeben.
        /// - Bei negativen Radikanden und geradem Wurzelgrad wird ebenfalls <see cref="double.NaN"/> zurückgegeben.
        /// - Wenn <paramref name="b"/> kein ganzzahliger Wert ist, wird der Bruch 1.0 / b verwendet; das Ergebnis folgt den Regeln von <see cref="Math.Pow(double,double)"/>.
        /// </remarks>
        public static double WurzelZiehen(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Fehler: Wurzelgrad darf nicht 0 sein!");
                return double.NaN;
            }

            if (a < 0 && b % 2 == 0)
            {
                Console.WriteLine("Fehler: Gerade Wurzel von negativen Zahlen nicht erlaubt!");
                return double.NaN;
            }

            return Math.Pow(a, 1.0 / b);
        }

        // === Fakultät ===
        /// <summary>
        /// Berechnet die Fakultät einer nicht-negativen ganzen Zahl n (n!).
        /// </summary>
        /// <param name="n">Eine nicht-negative ganze Zahl.</param>
        /// <returns>Das Ergebnis der Fakultätsberechnung als <see cref="long"/>.</returns>
        /// <exception cref="ArgumentException">Wird geworfen, wenn <paramref name="n"/> negativ ist.</exception>
        public static long Fakultaet(int n)
        {
            if (n < 0)
                throw new ArgumentException("Fakultät ist nur für nicht-negative ganze Zahlen definiert.");

            long ergebnis = 1;
            for (int i = 2; i <= n; i++)
                ergebnis *= i;

            return ergebnis;
        }

        // === Trigonometrie ===
        /// <summary>
        /// Berechnet den Sinus eines Winkels in Grad.
        /// </summary>
        /// <param name="grad">Winkel in Grad.</param>
        /// <returns>Der Sinus des Winkels.</returns>
        /// <remarks>Intern wird der Winkel in Radianten konvertiert (Grad * PI / 180).</remarks>
        public static double Sin(double grad)
        {
            double rad = grad * Math.PI / 180;
            return Math.Sin(rad);
        }

        /// <summary>
        /// Berechnet den Kosinus eines Winkels in Grad.
        /// </summary>
        /// <param name="grad">Winkel in Grad.</param>
        /// <returns>Der Kosinus des Winkels.</returns>
        public static double Cos(double grad)
        {
            double rad = grad * Math.PI / 180;
            return Math.Cos(rad);
        }

        /// <summary>
        /// Berechnet die Tangens eines Winkels in Grad.
        /// </summary>
        /// <param name="grad">Winkel in Grad.</param>
        /// <returns>Der Tangens des Winkels.</returns>
        /// <remarks>Bei Winkeln, bei denen der Kosinus 0 ist, liefert <see cref="Math.Tan(double)"/> entsprechend große Werte oder <see cref="double.NaN"/>.</remarks>
        public static double Tan(double grad)
        {
            double rad = grad * Math.PI / 180;
            return Math.Tan(rad);
        }

        // === Logarithmen ===
        /// <summary>
        /// Berechnet den natürlichen Logarithmus (ln) von x.
        /// </summary>
        /// <param name="x">Eingabewert (muss positiv sein, ansonsten liefert <see cref="double.NaN"/> oder <see cref="double.NegativeInfinity"/> gemäß Math.Log).</param>
        /// <returns>Den natürlichen Logarithmus von <paramref name="x"/>.</returns>
        public static double LogNatuerlich(double x)
        {
            return Math.Log(x); // ln(x)
        }

        /// <summary>
        /// Berechnet den Logarithmus zur Basis 10 von x.
        /// </summary>
        /// <param name="x">Eingabewert (muss positiv sein).</param>
        /// <returns>Den Logarithmus zur Basis 10 von <paramref name="x"/>.</returns>
        public static double LogZehner(double x)
        {
            return Math.Log10(x); // log10(x)
        }

        // === Prozentrechnung ===
        /// <summary>
        /// Berechnet den prozentualen Anteil eines Grundwerts.
        /// </summary>
        /// <param name="grundwert">Der Basiswert, von dem der Prozentsatz berechnet wird.</param>
        /// <param name="prozent">Der Prozentwert (z. B. 50 für 50%).</param>
        /// <returns>Der Anteil von <paramref name="grundwert"/> entsprechend <paramref name="prozent"/> Prozent.</returns>
        public static double Prozent(double grundwert, double prozent)
        {
            return grundwert * prozent / 100;
        }
    }
}
