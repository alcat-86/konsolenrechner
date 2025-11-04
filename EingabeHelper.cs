using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Konsolenrechner2
{
    /// <summary>
    /// Hilfsklasse zur sicheren und wiederverwendbaren Konsoleneingabe.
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
    }
}
