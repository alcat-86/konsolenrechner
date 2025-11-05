using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konsolenrechner2
{
    /// <summary>
    /// Statische Hilfsklasse mit grundlegenden Rechenoperationen.
    /// </summary>
    public static class Rechner
    {

        /// <summary>
        /// Addiert zwei ganze Zahlen und gibt das Ergebnis zurück.
        /// </summary>
        /// <param name="a">Erste ganze Zahl</param>
        /// <param name="b">Zweite ganze Zahl</param>
        /// <returns>Summe von a und b</returns>
        public static int Addiere(int a, int b)
        {
            return a + b;

        }

        /// <summary>
        /// Subtrahiert die zweite Zahl von der ersten Zahl.
        /// </summary>
        /// <param name="a">Minuend (erste Zahl)</param>
        /// <param name="b">Subtrahend (zweite Zahl)</param>
        /// <returns>Ergebnis der Subtraktion a - b</returns>
        public static int Subtrahiere(int a, int b)
        {
            return a - b;

        }

        /// <summary>
        /// Multipliziert zwei ganze Zahlen.
        /// </summary>
        /// <param name="a">Erste ganze Zahl</param>
        /// <param name="b">Zweite ganze Zahl</param>
        /// <returns>Produkt von a und b</returns>
        public static int Multipliziere(int a, int b)
        {
            return a * b;
        }

        /// <summary>
        /// Dividiert zwei Zahlen vom Typ <see cref="double"/>.
        /// </summary>
        /// <param name="a">Dividend</param>
        /// <param name="b">Divisor</param>
        /// <returns>Quotient a / b (bei b == 0 ergibt sich Infinity oder eine Ausnahme abhängig vom Aufruftyp)</returns>
        public static double Dividiere(double a, double b)
        {
            return a / b;
        }

        /// <summary>
        /// Berechnet die Potenz von <paramref name="a"/> hoch <paramref name="b"/>.
        /// </summary>
        /// <param name="a">Basis (ganze Zahl)</param>
        /// <param name="b">Exponent (ganze Zahl)</param>
        /// <returns>Ergebnis von Math.Pow(a, b) als <see cref="double"/></returns>
        public static double Potenzieren(int a, int b)
        {
            return Math.Pow(a, b);
        }

        /// <summary>
        /// Zieht die b-te Wurzel aus a (a^(1/b)).
        /// </summary>
        /// <param name="a">Wert, aus dem die Wurzel gezogen wird.</param>
        /// <param name="b">Wurzelgrad (z. B. 2 => Quadratwurzel). Darf nicht 0 sein.</param>
        /// <returns>
        /// Ergebnis der Wurzelberechnung als <see cref="double"/>.
        /// Gibt <see cref="double.NaN"/> zurück und schreibt eine Fehlermeldung in die Konsole,
        /// wenn <paramref name="b"/> == 0 oder bei geraden Wurzeln von negativen Zahlen.
        /// </returns>
        /// <remarks>
        /// Bei negativen Basiswerten und geradem Wurzelgrad wird NaN zurückgegeben,
        /// da die reelle gerade Wurzel einer negativen Zahl nicht definiert ist.
        /// Die Berechnung verwendet <see cref="Math.Pow(double,double)"/> mit Exponent 1.0 / b.
        /// Hinweis: Der Paritätscheck (<c>b % 2 == 0</c>) macht nur bei ganzzahligen Wurzelgraden
        /// Sinn; bei nicht-ganzzahligen Graden wird trotzdem die Berechnung durchgeführt.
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



    }
}
