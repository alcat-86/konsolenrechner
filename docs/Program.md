# Programmübersicht — `Program.cs`

Kurzbeschreibung

Das Programm `Program.cs` implementiert das Konsolen-Frontend für den "Konsolenrechner 2.0". Es stellt ein textbasiertes Haupt- und Mathe-Menü bereit, liest Benutzereingaben ein, ruft die Rechenlogik in `Rechner` auf und verwaltet die Rechenhistorie über `HistoryManager`.

Wichtige Bestandteile

- Klasse: `Program`
  - Verantwortlich für Menüführung, Ein-/Ausgabe und Ablaufsteuerung.

- Feld: `historyManager : HistoryManager`
  - Gemeinsame Instanz für die Anwendung.
  - Lädt beim Erzeugen vorhandene Historie aus `%APPDATA%\Konsolenrechner2\history.txt` und schreibt neue Einträge an das Ende der Datei.

- Methode: `ZurueckZumMenue()`
  - Liest eine Konsolenzeile ein und wertet "j" (ja) als Zustimmung zum Zurückkehren ins Mathemenü aus.
  - Rückgabe: `bool` — `true`, wenn der Benutzer "j" eingibt; sonst `false`.
  - Null-sicher: verwendet Null-Koaleszenz bei `Console.ReadLine()`.

- Methode: `ZumHauptmenue()`
  - Analog zu `ZurueckZumMenue()`, fragt aber explizit nach dem Zurückkehren ins Hauptmenü.

- Methode: `Mathemenue()`
  - Hauptschleife für das Mathemenü. Zeigt Optionen, liest die Auswahl und führt die passende Aktion aus.
  - Unterstützte Aktionen (gemäß Implementierung):
    1. Addieren (`EingabeHelper.EingabeInt`, `Rechner.Addiere`)
    2. Subtrahieren (`Rechner.Subtrahiere`)
    3. Multiplizieren (`Rechner.Multipliziere`)
    4. Dividieren (`Rechner.Dividiere`) — prüft Division durch 0
    5. Potenzieren (`Rechner.Potenzieren`)
    6. Wurzelziehen (`Rechner.WurzelZiehen`)
    7. Wissenschaftliche Funktionen (Untermenü mit Fakultät, Sin/Cos/Tan, ln, log10, Prozentrechnung)
    8. Rechenhistorie anzeigen (`historyManager.Anzeigen()`)
    9. Rechenhistorie löschen (`historyManager.Loeschen()`)
    10. Zurück zum Hauptmenü (fragt mit `ZumHauptmenue()` nach Bestätigung)

  - Ablauf:
    - Für Eingaben werden die Hilfsfunktionen in `EingabeHelper` benutzt, so dass ungültige Benutzereingaben zentral behandelt werden.
    - Ergebnisse werden auf der Konsole ausgegeben und zusätzlich in die Historie geschrieben (`historyManager.Add(...)`).
    - Nach den meisten Operationen wird der Benutzer gefragt, ob er zum Mathemenü zurückkehren möchte. Bei Ablehnung beendet die Methode die Ausführung und kehrt an den Aufrufer (häufig `Main`) zurück. In einigen Fällen (z. B. innerhalb des wissenschaftlichen Untermenüs) kann ein `return` das gesamte Programm beenden, je nach Aufrufkontext.

- Methode: `Main()`
  - Startpunkt der Anwendung. Zeigt das Hauptmenü mit zwei Optionen:
    - `1` — startet `Mathemenue()`
    - `2` — beendet das Programm

Bekannte Randfälle und Hinweise

- Menü-Text vs. Implementierung:
  - `Program.cs` implementiert Option 10 ("Zurück zum Hauptmenü"). Diese Option erscheint in der aktuellen Menüausgabe; ältere Versionen konnten hier abweichen. Dokumentation und Menütexte wurden deshalb aufeinander abgestimmt.

- Fehlerfälle und Validierung:
  - Division durch 0 wird abgefangen und als Fehlermeldung ausgegeben; in der Historie wird in diesem Fall "undefined" gespeichert.
  - `Rechner.WurzelZiehen(double a, double b)` kann für ungültige Kombinationen (z. B. `b == 0` oder negative Radikanden bei geraden Wurzeln) `NaN` liefern — eine zusätzliche Validierung in `EingabeHelper` oder `Rechner` ist empfehlenswert.
  - Fakultät (`Rechner.Fakultaet`) wirft bei ungültigen Eingaben eine `ArgumentException`; die Aufruferlogik fängt diese und schreibt einen entsprechenden Historieneintrag.

- Verhalten der Rückfragen:
  - Die Methoden `ZurueckZumMenue()` und `ZumHauptmenue()` werten einzig die Eingabe `"j"` (nach .ToLower()) als Zustimmung. Jegliche andere Eingabe wird als "nein" interpretiert.

Empfehlungen / mögliche Verbesserungen

- Validierung erweitern: Wurzelgrad ungleich 0 prüfen; bei Quadratwurzeln negative Radikanden abfangen oder komplexe Ergebnisse explizit ablehnen.
- Menüführung: Den Text für wissenschaftliche Funktionen und Rückkehrabfragen vereinheitlichen (z. B. konsistente Menüoptionen und klare Beschriftungen).
- Fehlerbehandlung: Historie-Schreiboperationen können IO-Fehler werfen; erwägen, Schreibfehler sauber zu behandeln und dem Benutzer eine Rückmeldung zu geben.
- Tests: Unit-Tests für `Rechner` hinzufügen (xUnit) und Integrationstests für `HistoryManager`-Dateizugriff.

Beispielausgabe

Willkommen beim Konsolenrechner 2.0
Hauptmenü:
1 - Mathematische Operationen
2 - Programm beenden

Mathemenü — bitte wähle eine Option:
(1) Addieren (a + b)
(2) Subtrahieren (a - b)
(3) Multiplizieren (a * b)
(4) Dividieren (a / b)
(5) Potenzieren (a ^ b)
(6) Wurzelziehen (b-te Wurzel von a)
(7) Wissenschaftliche Funktionen
(8) Rechenhistorie anzeigen
(9) Rechenhistorie löschen
(10) Zurück zum Hauptmenü

Lizenz / Hinweise

- Kommentare und Texte sind in deutscher Sprache gehalten, wie im Projekt üblich.
- Diese Dokumentation fasst den Code in `Program.cs` zusammen und soll als Lesedokument dienen; sie verändert keinen Programmcode.