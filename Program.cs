using System;
using System.ComponentModel;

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
       /// <summary>
        /// Zeigt das Mathe-Menü an, liest die Auswahl des Benutzers und führt die gewählte Operation aus.
        /// Die Menülogik verwendet eine while-Schleife und vermeidet rekursive Aufrufe.
        /// </summary>
        /// <remarks>
        /// Das Menü bleibt aktiv, bis der Benutzer explizit angibt, das Programm zu beenden
        /// (durch Eingabe von 'n' nach einer Operation) oder das Hauptmenü beendet wird.
        /// Jede Auswahl fordert die notwendigen Werte über `EingabeHelper` an und ruft
        /// die entsprechenden Methoden in `Rechner` auf.
        /// </remarks>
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
                Console.Write("Auswahl: ");
                // Lesen der Benutzereingabe; Null-sichere Verarbeitung durch Null-Koaleszenz
                string auswahl = (Console.ReadLine() ?? string.Empty).ToLower();

                switch (auswahl)
                {
                    case "1":
                        // Addition: Eingabe zweier ganzer Zahlen
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert1 = EingabeHelper.EingabeInt("erste Zahl: ");

                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert2 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        // Aufruf der Additionsmethode und Ausgabe des Ergebnisses
                        int summe = Rechner.Addiere(wert1, wert2);

                        Console.WriteLine("Addiert ergibt das: " + summe);

                        // Rückkehr ins Menü optional: Bei 'j' zurück, sonst Programm beenden
                        Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
                        if ((Console.ReadLine() ?? string.Empty).ToLower() != "j")
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return; // Methode verlassen -> zurück ins Hauptprogramm
                        }
                        break;

                    case "2":

                        // Subtraktion: Eingabe zweier ganzer Zahlen
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert3 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert4 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        // Aufruf der Subtraktionsmethode
                        int summe2 = Rechner.Subtrahiere(wert3, wert4);
                        Console.WriteLine("Subtrahiert ergibt das: " + summe2);
                        Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
                        if ((Console.ReadLine() ?? string.Empty).ToLower() != "j")
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "3":

                        // Multiplikation: Eingabe zweier ganzer Zahlen
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert5 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert6 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        // Aufruf der Multiplikationsmethode
                        int summe3 = Rechner.Multipliziere(wert5, wert6);
                        Console.WriteLine("Multipliziert ergibt das: " + summe3);
                        Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
                        if ((Console.ReadLine() ?? string.Empty).ToLower() != "j")
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "4":
                        // Division: Eingabe von double-Werten, damit auch Kommazahlen unterstützt werden
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        double wert7 = EingabeHelper.EingabeDouble("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        double wert8 = EingabeHelper.EingabeDouble("zweite Zahl: ");

                        // Schutz gegen Division durch Null
                        if (wert8 == 0)
                        {
                            Console.WriteLine("Eine Division durch Null ist nicht erlaubt.");
                        }
                        else
                        {
                            double summe4 = Rechner.Dividiere(wert7, wert8);
                            Console.WriteLine("Dividiert ergibt das: " + summe4);
                        }

                        Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
                        if ((Console.ReadLine() ?? string.Empty).ToLower() != "j")
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "5":

                        // Potenzberechnung: Eingabe zweier ganzer Zahlen
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert9 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert10 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        // Aufruf der Potenzfunktion (Basis, Exponent)
                        double summe5 = Rechner.Potenzieren(wert9, wert10);
                        Console.WriteLine("Die Potenz ergibt: " + summe5);
                        Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
                        if ((Console.ReadLine() ?? string.Empty).ToLower() != "j")
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "6":
//test
                        // Wurzelziehen: Eingabe zweier double-Werte
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        double wert11 = EingabeHelper.EingabeDouble("erste Zahl: ");
                        Console.WriteLine("Gebe bitte 2 für Quadratwurzel oder 3 für Kubikwurzel ein: ");
                        double wert12 = EingabeHelper.EingabeDouble("zweite Zahl: ");

                        //wurzel wird berechnet 
                        double summe6 = Rechner.WurzelZiehen(wert11, wert12);
                        Console.WriteLine("Die Wurzel ergibt: " + summe6);
                        Console.WriteLine("möchtest du zurück zum Mathemenü? (j/n)");
                        if ((Console.ReadLine() ?? string.Empty).ToLower() != "j")
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;
                    default:
                        // Ungültige Eingabe: Menü erneut anzeigen
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }
            }
        }


        /// <summary>
        /// Hauptmethode: Zeigt das Startmenü und ruft bei Auswahl das Mathemenü auf.
        /// </summary>
        /// <remarks>
        /// Das Hauptmenü ist sehr einfach gehalten: Entweder der Anwender startet das
        /// `Mathemenue` oder beendet das Programm. Nach Rückkehr aus `Mathemenue` wird
        /// das Programm beendet.
        /// </remarks>
        static void Main()
        {

            {
                // Ausgabe des Startmenüs
                Console.WriteLine("Willkommen beim Konsolenrechner 2.0 \n Hauptmenü");
                Console.WriteLine("1 - Mathematische Operationen");
                Console.WriteLine("2 - Programm beenden");
                Console.Write("Auswahl: ");
                string eingabe = (Console.ReadLine() ?? string.Empty);

                switch (eingabe)
                {
                    case "1":
                        // Benutzer wählt das Mathemenü
                        Mathemenue(); 
                        break;

                    case "2":
                        // Programm beenden
                        Console.WriteLine("Programm wird beendet...");
                        break;

                    default:
                        // Ungültige Eingabe führt zu keiner Aktion außer einer Fehlermeldung
                        Console.WriteLine("Ungültige Eingabe!");
                        break;
                }
            }


            // Hinweis zur Beendigung des Programms (wird immer ausgegeben bevor die Anwendung endet)
            Console.WriteLine("Programm wird beendet");
        }

    }
}
