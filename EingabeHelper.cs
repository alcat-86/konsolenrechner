using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konsolenrechner2
{
    /// <summary>
    /// Hilfsklasse zur sicheren und wiederverwendbaren Konsoleneingabe.
    /// Bietet Funktionen zum Einlesen und Validieren von Zahlen aus der Konsole.
    /// </summary>
    /// <remarks>
    /// Diese statische Klasse kapselt die wiederkehrende Logik zum Einlesen
    /// und Validieren von Zahlen aus der Konsole. Fehlerhafte Eingaben werden
    /// abgefangen und der Benutzer wird zur erneuten Eingabe aufgefordert.
    /// </remarks>
    public static class EingabeHelper
    {
        /// <summary>
        /// Liest eine ganze Zahl (<see cref="int"/>) von der Konsole ein und validiert die Eingabe.
        /// Bei ungültiger Eingabe wird der Benutzer zur erneuten Eingabe aufgefordert.
        /// </summary>
        /// <param name="text">Die Eingabeaufforderung, die vor der Zahl angezeigt wird.</param>
        /// <returns>Die erfolgreich geparste ganze Zahl.</returns>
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
        /// Liest eine Gleitkommazahl (<see cref="double"/>) von der Konsole ein und validiert die Eingabe.
        /// Bei ungültiger Eingabe wird der Benutzer zur erneuten Eingabe aufgefordert.
        /// </summary>
        /// <param name="text">Die Eingabeaufforderung, die vor der Zahl angezeigt wird.</param>
        /// <returns>Die erfolgreich geparste Zahl vom Typ <see cref="double"/>.</returns>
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
        /// Liest den Wurzelgrad von der Konsole ein und validiert die Eingabe.
        /// Der Wurzelgrad darf nicht 0 sein (Division durch Null bei Berechnung).
        /// </summary>
        /// <param name="text">Die Eingabeaufforderung, die vor dem Wurzelgrad angezeigt wird.</param>
        /// <returns>Der validierte Wurzelgrad als <see cref="double"/> (nicht 0).</returns>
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
        /// Liest den Radikand für eine Wurzelrechnung ein und validiert die Eingabe in Abhängigkeit vom Wurzelgrad.
        /// Bei geradem Wurzelgrad ist ein negativer Radikand nicht erlaubt (ergibt keine reelle Zahl).
        /// </summary>
        /// <param name="text">Die Eingabeaufforderung, die vor dem Radikand angezeigt wird.</param>
        /// <param name="grad">Der Wurzelgrad, der zur Validierung des Radikanden herangezogen wird.</param>
        /// <returns>Der validierte Radikand als <see cref="double"/>.</returns>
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
