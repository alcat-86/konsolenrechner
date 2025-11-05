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
        /// In-Memory-Speicher der Rechenhistorie.
        /// </summary>
        /// <remarks>
        /// Die Liste enthält während der Laufzeit alle bisherigen Rechenoperationen als formatierte Strings.
        /// Bei Programmstart werden zusätzliche Einträge aus der Datei <see cref="historyFile"/> geladen.
        /// Änderungen an dieser Liste werden nicht automatisch in die Datei geschrieben — dazu muss
        /// <see cref="AddToHistory(string)"/> benutzt werden.
        /// </remarks>
        static List<string> history = new List<string>();

        /// <summary>
        /// Pfad zur Datei, in der die Rechenhistorie persistiert wird.
        /// </summary>
        /// <remarks>
        /// Der Wert ist relativ zum aktuellen Arbeitsverzeichnis des Programms. Wird beim Schreiben
        /// von Historie mit <see cref="File.AppendAllText(string, string)"/> verwendet.
        /// </remarks>
        static string historyFile = "history.txt";

        /// <summary>
        /// Lädt die Rechenhistorie aus der Datei in den Arbeitsspeicher (<see cref="history"/>).
        /// </summary>
        /// <remarks>
        /// Wenn die Datei nicht existiert, passiert nichts. Bereits vorhandene Einträge
        /// in <see cref="history"/> werden beibehalten und die geladenen Zeilen angehängt.
        /// </remarks>
        static void LadeHistory()
        {
            if (File.Exists(historyFile))
            {
                var lines = File.ReadAllLines(historyFile);
                history.AddRange(lines);
            }
        }

        /// <summary>
        /// Fügt einen Eintrag zur Rechenhistorie hinzu und speichert ihn in der Datei.
        /// </summary>
        /// <param name="eintrag">Der zu speichernde Historieneintrag.</param>
        /// <remarks>
        /// Der Eintrag wird zuerst in die In-Memory-Liste <see cref="history"/> eingefügt und
        /// anschließend an die Datei <see cref="historyFile"/> angehängt. Bei einem Fehler während
        /// des Dateizugriffs wird eine Ausnahme ausgelöst (nicht abgefangen).
        /// </remarks>
        static void AddToHistory(string eintrag)
        {
            history.Add(eintrag);
            File.AppendAllText(historyFile, eintrag + Environment.NewLine);

        }

        /// <summary>
        /// Gibt die aktuelle Rechenhistorie auf der Konsole aus.
        /// </summary>
        /// <remarks>
        /// Wenn keine Einträge vorhanden sind, wird eine entsprechende Meldung ausgegeben.
        /// Diese Methode verändert die Historie nicht, sie gibt sie nur formatiert aus.
        /// </remarks>
        static void AnzeigenHistory()
        {
            if (history.Count == 0)
            {
                Console.WriteLine("Keine Rechenhistorie vorhanden.");
                return;
            }

            Console.WriteLine("----------------Rechenhistorie----------------");
            foreach (var eintrag in history)
            {
                Console.WriteLine(eintrag);
            }
            Console.WriteLine("----------------------------------------------");
        }

        /// <summary>
        /// Löscht die Historien-Datei von der Festplatte, falls vorhanden.
        /// </summary>
        /// <remarks>
        /// Diese Methode entfernt nur die Datei "history.txt". Die In-Memory-Liste
        /// <see cref="history"/> wird nicht automatisch geleert. Wenn sowohl Datei als
        /// auch In-Memory-Einträge gelöscht werden sollen, muss zusätzlich
        /// <c>history.Clear()</c> aufgerufen werden.
        /// </remarks>
        /// 
        static bool Bestaetigung(string frage)
{
    Console.WriteLine(frage + " (j/n)");
    return (Console.ReadLine() ?? "").ToLower() == "j";
}
          static void LoescheHistory()
        {   while (true)
            {
                Console.WriteLine("Wähle bitte aus folgenden Optionen:");
                Console.WriteLine("(1) Nur In-Memory-Historie löschen");
                Console.WriteLine("(2) Nur Datei-Historie löschen");
                Console.WriteLine("(3) Beide Historien löschen");
                Console.WriteLine("(4) Zurück zum Mathemenü");
                Console.Write("Auswahl: ");

                string auswahl = Console.ReadLine();
                switch (auswahl)
                {
                    case "1":
                        if (Bestaetigung("Sind Sie sicher, dass Sie die In-Memory-Historie löschen möchten?"))
                        {
                            history.Clear();
                        
                            Console.WriteLine("In-Memory-Historie gelöscht.");
                        }
                        else ZurueckZumMenue();
                        return;
                    case "2":
                        Console.WriteLine("Sind Sie sich sicher, dass Sie die In-Memory-Historie löschen möchten? (j/n)");
                        string bestaetigung = Console.ReadLine() ?? "";
                        if (bestaetigung.ToLower() == "j")
                        {
                            string dateiPfad = "history.txt";
                            if (File.Exists(dateiPfad))
                            {
                                File.Delete(dateiPfad);
                                Console.WriteLine("Datei-Historie gelöscht.");
                            }
                            else
                            {
                                Console.WriteLine("Keine Datei-Historie zum Löschen gefunden.");
                            }
                        }
                        else ZurueckZumMenue();
                    return;

                    case "3":
                        Console.WriteLine("Sind Sie sich sicher, dass Sie die In-Memory-Historie löschen möchten? (j/n)");
                        string bestaetigung = Console.ReadLine() ?? "";
                        if (bestaetigung.ToLower() == "j")
                        {
                            history.Clear();
                            string dateiPfad2 = "history.txt";
                            if (File.Exists(dateiPfad2))
                            {
                                File.Delete(dateiPfad2);
                            }
                            Console.WriteLine("Beide Historien gelöscht.");
                        }
                        else ZurueckZumMenue();
                        return;
                    case "4":
                        return; // Zurück zum Mathemenü
                    default:
                        Console.WriteLine("Ungültige Eingabe! Bitte erneut versuchen.");
                        return;
                }
            }       
        }

        /// <summary>
        /// Zeigt das Mathe-Menü an, liest die Auswahl des Benutzers und führt die gewählte Operation aus.
        /// </summary>
        /// <remarks>
        /// Das Menü bleibt aktiv, bis der Benutzer explizit angibt, das Programm zu beenden
        /// (durch Eingabe von 'n' nach einer Operation) oder das Hauptmenü beendet wird.
        /// Jede Auswahl fordert die notwendigen Werte über `EingabeHelper` an und ruft
        /// die entsprechenden Methoden in `Rechner` auf.
        /// 
        /// Validierung und Verhalten:
        /// - Die Methode selbst führt nur einfache Plausibilitätsprüfungen (z. B. Division durch Null) durch.
        /// - Detailliertere Eingabevalidierung liegt in `EingabeHelper` (z. B. wiederholte Abfrage bis gültige Zahl).
        /// - Bei ungültiger Menüauswahl wird eine Fehlermeldung ausgegeben und das Menü erneut gezeigt.
        /// 
        /// Ablauf (Kurzfassung):
        /// 1. Menü anzeigen (Optionen 1–6).
        /// 2. Auswahl einlesen und je nach Fall die benötigten Werte abfragen.
        /// 3. Rechenoperation über `Rechner` ausführen und Ergebnis anzeigen.
        /// 4. Nutzer fragen, ob er zurück zum Mathemenü möchte; bei 'n' wird die Methode beendet.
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
                Console.WriteLine("(7) Rechenhistorie anzeigen: ");
                Console.WriteLine("(8) Rechenhistorie löschen: ");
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

                        AddToHistory($"{wert1} + {wert2} = {summe}");

                        // Korrekte Handhabung: Wenn der Benutzer NICHT zurück möchte, Programm beenden.
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return; // Methode verlassen -> zurück ins Hauptprogramm
                        }
                        // andernfalls weitermachen und Menü erneut zeigen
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

                        AddToHistory($"{wert3} - {wert4} = {summe2}");

                        // Wenn der Benutzer NICHT zurück möchte, Programm beenden.
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "3":

                        // Multiplikation: Eingabe zweier ganter Zahlen
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        int wert5 = EingabeHelper.EingabeInt("erste Zahl: ");
                        Console.WriteLine("geben Sie die zweite Zahl ein:");
                        int wert6 = EingabeHelper.EingabeInt("zweite Zahl: ");

                        // Aufruf der Multiplikationsmethode
                        int summe3 = Rechner.Multipliziere(wert5, wert6);
                        Console.WriteLine("Multipliziert ergibt das: " + summe3);

                        AddToHistory($"{wert5} * {wert6} = {summe3}");

                        if (!ZurueckZumMenue())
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

                        AddToHistory($"{wert7} / {wert8} = {(wert8 == 0 ? "undefined" : Rechner.Dividiere(wert7, wert8).ToString())}");



                        if (!ZurueckZumMenue())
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
                        AddToHistory($"{wert9} ^ {wert10} = {summe5}");
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "6":

                        // Wurzelziehen:
                        // Erwartete Eingaben:
                        //  - erste Zahl (wert11): Radikand — die Zahl, aus der die Wurzel gezogen werden soll (double)
                        //  - zweite Zahl (wert12): Wurzelexponent — z. B. 2 für Quadratwurzel, 3 für Kubikwurzel (double)
                        // Hinweise zum Verhalten:
                        //  - Die Methode `Rechner.WurzelZiehen(a, b)` verwendet intern `Math.Pow(a, 1.0 / b)`.
                        //    Deshalb ist ein Exponent von 0 nicht zulässig (Division durch Null).
                        //  - Bei geraden Wurzeln (z. B. b == 2) einer negativen Radikanden (a < 0) führt die Berechnung
                        //    zu einem nicht-reellen Ergebnis und `Math.Pow` liefert `NaN`.
                        //  - Diese Kommentare dokumentieren die Erwartung an die Eingaben; die eigentliche Validierung
                        //    (z. B. Verbot von b == 0 oder spezielle Behandlung negativer Werte) müsste in
                        //    `EingabeHelper` oder `Rechner` erfolgen, wenn ein anderes Verhalten gewünscht ist.
                        Console.WriteLine("gebe bitte deine erste Zahl ein: ");
                        double wert11 = EingabeHelper.EingabeDouble("erste Zahl: ");
                        Console.WriteLine("Gebe bitte 2 für Quadratwurzel oder 3 für Kubikwurzel ein: ");
                        double wert12 = EingabeHelper.EingabeDouble("zweite Zahl: ");


                        double summe6 = Rechner.WurzelZiehen(wert11, wert12);
                        Console.WriteLine("Die Wurzel ergibt: " + summe6);
                        AddToHistory($"{wert11}^(1/{wert12}) = {summe6}");

                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;

                    case "7":
                        // Rechenhistorie anzeigen
                        AnzeigenHistory();
                        if (!ZurueckZumMenue())
                        {
                            Console.WriteLine("Programm wird beendet...");
                            return;
                        }
                        break;


                    case "8":

                        LoescheHistory();
                                   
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
        /// <c>Mathemenue</c> oder beendet das Programm. Nach Rückkehr aus <c>Mathemenue</c> wird
        /// das Programm beendet.
        /// 
        /// Ablauf:
        /// - Ausgabe des Startmenüs mit zwei Auswahlmöglichkeiten.
        /// - Liest die Benutzereingabe von der Konsole.
        /// - Bei Auswahl "1" wird die Methode <see cref="Mathemenue"/> aufgerufen.
        /// - Bei Auswahl "2" wird ein Beendigungs-Hinweis ausgegeben und die Methode kehrt zurück.
        /// 
        /// Dieses Programm hat keinen Rückgabewert und verwendet keine Kommandozeilenparameter.
        /// </remarks>
        static void Main()
        {

            // Historie beim Programmstart laden (falls vorhanden)
            LadeHistory();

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


            
        }

    }
}
