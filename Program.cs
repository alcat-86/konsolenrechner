using System;
using System.Collections.Generic;
using System.IO;

namespace Konsolenrechner2
{
    /// <summary>
    /// Enthält den einfachen Konsolenrechner mit Grundoperationen und einem Menü.
    /// </summary>
    /// <remarks>
    /// Dieses Programm demonstriert ein einfaches Konsolenmenü, mit dem der Benutzer
    /// Rechenoperationen auswählen und ausführen kann. Die eigentlichen Rechenoperationen
    /// werden in der Klasse `Rechner` implementiert. Die Eingabevalidierung wird durch
    /// `EingabeHelper` gehandhabt.
    /// </remarks>
    class Program
    {
        // Gemeinsame HistoryManager-Instanz für das Programm
        private static readonly HistoryManager historyManager = new HistoryManager();

        /// <summary>
        /// Fragt den Benutzer, ob er zum Mathemenü zurückkehren möchte.
        /// </summary>
        /// <returns>
        /// <c>true</c>, wenn der Benutzer 'j' (für "ja") eingibt; andernfalls <c>false</c>.
        /// </returns>
        /// <remarks>
        /// Liest eine Zeile von der Konsole und wertet sie null-sicher aus (Null-Koaleszenz).
        /// Die Eingabe wird in Kleinbuchstaben konvertiert und mit 'j' verglichen.
        /// Diese Hilfsmethode kapselt die wiederkehrende Abfrage nach dem Zurückkehren ins Menü.
        /// </remarks>
        static bool ZurueckZumMenue()
        {
            Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
            return (Console.ReadLine() ?? "").ToLower() == "j";
        }

        /// <summary>
        /// Zeigt das Mathe-Menü an, liest die Auswahl des Benutzers und führt die gewählte Operation aus.
        /// </summary>
        static void Mathemenue()
        {
            while (true)
            {
                // Menüausgabe: Übersicht der verfügbaren Operationen
                Console.WriteLine("Wähle bitte aus:");
                Console.WriteLine("(1) Addieren: ");
                Console.WriteLine("(2) Subtrahieren: ");
                Console.WriteLine("(3) Multiplizieren: ");
                Console.WriteLine("(4) Dividieren: ");      
                Console.WriteLine("(5) Potenzieren: ");
                Console.WriteLine("(6) Wurzelziehen: ");
                Console.WriteLine("(7) Rechenhistorie anzeigen: ");
                Console.WriteLine("(8) Rechenhistorie löschen: ");
                Console.Write("Auswahl: ");
                string auswahl = (Console.ReadLine() ?? string.Empty).ToLower();

                switch (auswahl)
                {
                    case "1":
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert1 = EingabeHelper.EingabeInt("erste Zahl: ");

                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert2 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        int summe = Rechner.Addiere(wert1, wert2);

                        Console.WriteLine("Addiert ergibt das: " + summe);

                        // Direkter Aufruf der HistoryManager-Instanz
                        historyManager.Add($"{wert1} + {wert2} = {summe}");

                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "2":
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert3 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert4 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        int summe2 = Rechner.Subtrahiere(wert3, wert4);
                        Console.WriteLine("Subtrahiert ergibt das: " + summe2);

                        historyManager.Add($"{wert3} - {wert4} = {summe2}");

                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "3":
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert5 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert6 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        int summe3 = Rechner.Multipliziere(wert5, wert6);
                        Console.WriteLine("Multipliziert ergibt das: " + summe3);

                        historyManager.Add($"{wert5} * {wert6} = {summe3}");

                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "4":
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        double wert7 = EingabeHelper.EingabeDouble("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        double wert8 = EingabeHelper.EingabeDouble("zweite Zahl: ");

                        if (wert8 == 0)
                        {
                            Console.WriteLine("Eine Division durch Null ist nicht erlaubt.");
                            historyManager.Add($"{wert7} / {wert8} = undefined");
                        }
                        else
                        {
                            double summe4 = Rechner.Dividiere(wert7, wert8);
                            Console.WriteLine("Dividiert ergibt das: " + summe4);
                            historyManager.Add($"{wert7} / {wert8} = {summe4}");
                        }

                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "5":
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert9 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert10 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        double summe5 = Rechner.Potenzieren(wert9, wert10);
                        Console.WriteLine("Die Potenz ergibt: " + summe5);
                        historyManager.Add($"{wert9} ^ {wert10} = {summe5}");
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "6":
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        double wert11 = EingabeHelper.EingabeDouble("erste Zahl: ");
                        Console.WriteLine("Gebe bitte 2 für Quadratwurzel oder 3 für Kubikwurzel ein: ");
                        double wert12 = EingabeHelper.EingabeDouble("zweite Zahl: ");

                        double summe6 = Rechner.WurzelZiehen(wert11, wert12);
                        Console.WriteLine("Die Wurzel ergibt: " + summe6);
                        historyManager.Add($"{wert11}^(1/{wert12}) = {summe6}");

                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "7":
                        // Rechenhistorie anzeigen
                        historyManager.Anzeigen();
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "8":
                        // Rechenhistorie löschen
                        historyManager.Loeschen();
                        Console.WriteLine("Rechenhistorie gelöscht.");
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    default:
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }

            }
        }

        /// <summary>
        /// Hauptmethode: Zeigt das Startmenü und ruft bei Auswahl das Mathemenü auf.
        /// </summary>
        static void Main()
        {
            // Die HistoryManager-Instanz wurde beim Typinitialisierer angelegt und hat die Historie geladen.

            Console.WriteLine("Willkommen beim Konsolenrechner 2.0 \n Hauptmenü");
            Console.WriteLine("1 - Mathematische Operationen");
            Console.WriteLine("2 - Programm beenden");
            Console.Write("Auswahl: ");
            string eingabe = (Console.ReadLine() ?? string.Empty);

            switch (eingabe)
            {
                case "1":
                    Mathemenue(); 
                    break;

                case "2":
                    Console.WriteLine("Programm wird beendet...");
                    break;

                default:
                    Console.WriteLine("Ungültige Eingabe!");
                    break;
            }
        }

    }
}
