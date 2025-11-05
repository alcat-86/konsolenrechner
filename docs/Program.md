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

Aktualisierungen (neu)

- Eingabe-Validierung für Wurzeln:
  - Die Klasse `EingabeHelper` wurde um zwei Validierungsfunktionen erweitert:
    - `EingabeWurzelGrad(string text)` — liest und validiert den Wurzelgrad; der Grad darf nicht `0` sein.
    - `EingabeRadikand(string text, double grad)` — liest den Radikand und validiert ihn in Abhängigkeit vom Wurzelgrad (`grad`). Bei geradem Grad ist ein negativer Radikand nicht erlaubt (führt zu keinem reellen Ergebnis).
  - Beide Methoden verwenden `EingabeDouble(...)` als Basis und geben aussagekräftige Fehlermeldungen bei ungültiger Eingabe.

- Änderung in `Mathemenue` (Fall 6 — Wurzelziehen):
  - Die Eingabereihenfolge wurde angepasst: zuerst wird der Wurzelgrad über `EingabeWurzelGrad` eingeholt, danach der Radikand über `EingabeRadikand` (die Validierung des Radikanden benötigt den Grad).
  - Dadurch werden ungültige Kombinationen (z. B. gerader Grad + negativer Radikand, bzw. Grad = 0) bereits vor dem Aufruf von `Rechner.WurzelZiehen` abgefangen.
  - Historieneintrag und Konsolenausgabe verwenden nun die Reihenfolge `Radikand^(1/Grad)`.

- Logging & Fehlerprotokollierung:
  - Ein globaler Logger wurde ergänzt: `Logger.Default`.
  - Alle relevanten Catch-Blöcke in `Program.cs`, `MatheMenue.cs`, `HistoryManager.cs` und `WissenschaftsMenue.cs` schreiben nun zusätzlich zur Konsolenausgabe die Ausnahmeinformationen in die Datei `%APPDATA%\\Konsolenrechner2\\log.txt`.
  - Ziel: Unabhängig von der Konsole werden unerwartete Fehler zentral persistent protokolliert, damit sie später nachverfolgt werden können. Das Logging ist fehlertolerant: Fehler beim Schreiben ins Log dürfen das Programm nicht zum Absturz bringen.

Bekannte Randfälle und Hinweise

- Menü-Text vs. Implementierung:
  - Die Menüausgabe wurde an die Implementierung angepasst; Option 6 ist sichtbar und verwendet die neuen Validierungsfunktionen.

- Fehlerfälle und Validierung:
  - `Rechner.WurzelZiehen(double a, double b)` verwendet intern `Math.Pow(a, 1.0 / b)`. Die Eingabevalidierung in `EingabeHelper` reduziert die Wahrscheinlichkeit von `NaN`-Ergebnissen (z. B. bei geradem Grad und negativem Radikand).
  - Bei Division durch 0 schreibt das Programm `undefined` in die Historie.
  - I/O-Fehler beim Schreiben der Historie werden in die Konsole ausgegeben und zusätzlich mit `Logger.Default` protokolliert.

- Verhalten der Rückfragen:
  - Die Methoden `ZurueckZumMenue()` und `ZumHauptmenue()` werten einzig die Eingabe `"j"` (nach .ToLower()) als Zustimmung. Jegliche andere Eingabe wird als "nein" interpretiert.

Empfehlungen / mögliche Verbesserungen

- Validierung erweitern: Weitere Prüfungen (z. B. ganzzahliger Wurzelgrad falls erforderlich) könnten ergänzt werden, falls gewisse Operationen nur mit Integer-Graden sinnvoll sind.
- Menüführung: Rückfragen und Menütexte vereinheitlichen (z. B. konsistente Formulierungen für Ja/Nein-Abfragen).
- Fehlerbehandlung: Historie-Schreiboperationen und Log-Schreiboperationen können IO-Fehler werfen; erwägen, dem Benutzer mehr Kontext oder Wiederholungsoptionen zu geben.
- Log-Level: Einfache Level wie `INFO`/`WARN`/`ERROR` könnten als Präfix in `Logger.Add` ergänzt werden, um die Auswertung der Logdatei zu erleichtern.
- Tests: Unit-Tests für `Rechner` und Integrationstests für `HistoryManager`-Dateizugriff sind empfehlenswert.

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