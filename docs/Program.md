# Programmübersicht — `Program.cs`

## Kurzbeschreibung

Das Programm `Program.cs` implementiert das Konsolen-Frontend für den "Konsolenrechner 2.0". Es stellt das Hauptmenü bereit und delegiert die mathematischen Operationen an separate Menüklassen (`MatheMenue`, `WissenschaftsMenue`). Die Rechenhistorie wird über `HistoryManager` verwaltet, und alle Benutzerinteraktionen verwenden konsistent den `UIHelper`.

## Wichtige Bestandteile

### Klasse: `Program`
- **Verantwortlichkeit**: Hauptmenü-Steuerung und Anwendungseingang
- **Neue Architektur**: Delegiert komplexe Operationen an spezialisierte Menüklassen

### Feld: `historyManager : HistoryManager`
- Gemeinsame Instanz für die gesamte Anwendung
- Lädt beim Erzeugen vorhandene Historie aus `%APPDATA%\Konsolenrechner2\history.txt`
- Schreibt neue Einträge an das Ende der Datei
- Behandelt I/O-Fehler mit Logging über `Logger.Default`

### UI-Helper Integration
- **`AskYesNo(string prompt)`**: Wrapper-Methode, delegiert an `UIHelper.AskYesNo()`
- **`ZurueckZumMenue()`**: Verwendet `UIHelper` für konsistente Ja/Nein-Abfragen
- **`ZumHauptmenue()`**: Nutzt `UIHelper.ConfirmReturnToMain()` für standardisierte Rückfragen

### Menü-Delegation
- **`MatheMenue`**: Separate Klasse für mathematische Operationen (Grundrechenarten, wissenschaftliche Funktionen)
- **`WissenschaftsMenue`**: Spezialisierte Klasse für erweiterte mathematische Funktionen
- **Alle Menüs** verwenden einheitlich `UIHelper` für Benutzerinteraktionen

### Neue Architektur: Menü-Klassen
Die mathematischen Operationen wurden aus `Program.cs` in separate Klassen ausgelagert:

#### `MatheMenue`-Klasse
- **Verantwortlichkeit**: Grundlegende und erweiterte mathematische Operationen
- **Unterstützte Aktionen**:
  1. Addieren (`EingabeHelper.EingabeInt`, `Rechner.Addiere`)
  2. Subtrahieren (`Rechner.Subtrahiere`) 
  3. Multiplizieren (`Rechner.Multipliziere`)
  4. Dividieren (`Rechner.Dividiere`) — prüft Division durch 0
  5. Potenzieren (`Rechner.Potenzieren`)
  6. Wurzelziehen (`Rechner.WurzelZiehen`) — mit verbesserter Eingabevalidierung
  7. Wissenschaftliche Funktionen (delegiert an `WissenschaftsMenue`)
  8. Rechenhistorie anzeigen
  9. Rechenhistorie löschen  
  10. Zurück zum Hauptmenü
  11. Letzte Rechnung wiederholen (neue Funktion)
  
#### `WissenschaftsMenue`-Klasse  
- **Spezialisiert auf**: Fakultät, Trigonometrie (Sin/Cos/Tan), Logarithmen (ln, log10), Prozentrechnung
- **Integration**: Nahtlose Rückkehr zum `MatheMenue` oder Hauptmenü

#### Verbesserter Ablauf:
- **Eingabevalidierung**: Zentral über `EingabeHelper` mit spezialisierten Methoden für Wurzeln
- **Fehlerbehandlung**: Umfassende Exception-Behandlung mit Logging
- **UI-Konsistenz**: Alle Menüs verwenden `UIHelper` für einheitliche Benutzerführung
- **Historie-Integration**: Automatisches Protokollieren aller Berechnungen

### Methode: `Main()`
- **Startpunkt** der Anwendung mit erweitertem Hauptmenü
- **Optionen**:
  - `1` — Mathematische Operationen (startet `MatheMenue`)
  - `2` — Rechenhistorie anzeigen
  - `3` — Rechenhistorie löschen (mit Sicherheitsabfrage über `UIHelper`)
  - `4` — Programm beenden
- **Fehlerbehandlung**: Umfassende Try-Catch-Blöcke für I/O- und Zugriffsfehler
- **Logging**: Unerwartete Fehler werden über `Logger.Default` protokolliert

## Aktuelle Architektur-Verbesserungen

- Eingabe-Validierung f�r Wurzeln:
  - Die Klasse `EingabeHelper` wurde um zwei Validierungsfunktionen erweitert:
    - `EingabeWurzelGrad(string text)` � liest und validiert den Wurzelgrad; der Grad darf nicht `0` sein.
    - `EingabeRadikand(string text, double grad)` � liest den Radikand und validiert ihn in Abh�ngigkeit vom Wurzelgrad (`grad`). Bei geradem Grad ist ein negativer Radikand nicht erlaubt (f�hrt zu keinem reellen Ergebnis).
  - Beide Methoden verwenden `EingabeDouble(...)` als Basis und geben aussagekr�ftige Fehlermeldungen bei ung�ltiger Eingabe.

- �nderung in `Mathemenue` (Fall 6 � Wurzelziehen):
  - Die Eingabereihenfolge wurde angepasst: zuerst wird der Wurzelgrad �ber `EingabeWurzelGrad` eingeholt, danach der Radikand �ber `EingabeRadikand` (die Validierung des Radikanden ben�tigt den Grad).
  - Dadurch werden ung�ltige Kombinationen (z. B. gerader Grad + negativer Radikand, bzw. Grad = 0) bereits vor dem Aufruf von `Rechner.WurzelZiehen` abgefangen.
  - Historieneintrag und Konsolenausgabe verwenden nun die Reihenfolge `Radikand^(1/Grad)`.

### UIHelper-Integration & Code-Refactoring
- **Zentralisierung**: Alle Ja/Nein-Abfragen verwenden konsistent `UIHelper`-Methoden
- **Eliminierung von Duplikaten**: Entfernung redundanter `AskYesNo`-Implementierungen
- **Standardisierte Methoden**:
  - `UIHelper.ConfirmStayInMenu()` — "Möchtest du im Mathemenü bleiben?"
  - `UIHelper.ConfirmReturnToMain()` — "Möchtest du zum Hauptmenü zurückkehren?"
  - `UIHelper.AskYesNo(prompt)` — Flexible Ja/Nein-Abfragen
- **Vorteile**: Bessere Wartbarkeit, konsistente UX, zentrale Änderungsmöglichkeiten

### Neue Wiederholungs-Funktionalität
- **`Rechenwiederholung`-Klasse**: Statische Methoden zur Wiederholung der letzten Berechnung
- **Integration**: Option 11 im Mathemenü für schnelle Wiederholung
- **Sicherheit**: Null-sichere Implementierung mit `HistoryManager`-Parameter
- **Benutzerfreundlich**: Zeigt letzte Berechnung an und fragt nach Bestätigung
- **Erweiterbar**: Grundlage für zukünftige automatische Wiederholungslogik

### Logging & Fehlerprotokollierung:
- **Globaler Logger**: `Logger.Default` für zentrale Protokollierung
- **Umfassende Abdeckung**: Alle Catch-Blöcke in `Program.cs`, `MatheMenue.cs`, `HistoryManager.cs`, `WissenschaftsMenue.cs`
- **Persistente Protokollierung**: `%APPDATA%\Konsolenrechner2\log.txt`
- **Fehlertolerant**: Logging-Fehler bringen das Programm nicht zum Absturz
- **Ziel**: Nachverfolgbare Fehlerdiagnose unabhängig von der Konsole

## Bekannte Randfälle und Hinweise

### Menü-Konsistenz:
- **Vollständige Implementierung**: Alle angezeigten Menüoptionen sind implementiert
- **Erweiterte Validierung**: Option 6 (Wurzelziehen) verwendet spezialisierte Eingabeprüfung
- **Modulare Struktur**: Menüs sind in separate Klassen aufgeteilt für bessere Wartbarkeit

### Fehlerbehandlung und Validierung:
- **Wurzelziehen**: `Rechner.WurzelZiehen(double a, double b)` mit `Math.Pow(a, 1.0 / b)`
- **Eingabevalidierung**: `EingabeHelper` verhindert `NaN`-Ergebnisse (geradere Grad + negativer Radikand)
- **Division durch Null**: Schreibt `undefined` in die Historie mit entsprechender Meldung
- **I/O-Fehler**: Konsolen- und Log-Ausgabe für Historie-Schreibfehler
- **Exception-Handling**: Spezifische Behandlung für `IOException`, `UnauthorizedAccessException`

### UI-Verhalten:
- **Konsistente Rückfragen**: Alle `UIHelper`-Methoden werten nur `"j"` als Zustimmung
- **Null-sichere Eingaben**: Verwendung von Null-Coalescing bei `Console.ReadLine()`
- **Einheitliche Formatierung**: Standardisierte Ja/Nein-Suffixe "(j = ja / n = nein)"

## Empfehlungen / mögliche Verbesserungen

### Bereits implementierte Verbesserungen:
- ✅ **UI-Konsistenz**: `UIHelper` eliminiert redundante Ja/Nein-Abfragen
- ✅ **Modulare Architektur**: Trennung in `MatheMenue`, `WissenschaftsMenue`, `Program`
- ✅ **Umfassende Fehlerbehandlung**: Exception-spezifische Behandlung mit Logging
- ✅ **Eingabevalidierung**: Spezialisierte Methoden für komplexe Operationen (Wurzeln)

### Potenzielle Erweiterungen:
- **Erweiterte Validierung**: Ganzzahlige Wurzelgrade für spezielle Operationen
- **Log-Level**: `INFO`/`WARN`/`ERROR`-Präfixe in `Logger.Add` für bessere Auswertung
- **Wiederholungsoptionen**: Retry-Mechanismen bei I/O-Fehlern für Historie/Logs  
- **Konfiguration**: Anpassbare Dateipfade für Historie und Logs
- **Tests**: Unit-Tests für `Rechner`, Integrationstests für `HistoryManager`
- **Internationalisierung**: Unterstützung für mehrere Sprachen

## Beispielausgabe

```
Hauptmenü — bitte wähle eine Option:
(1) Mathematische Operationen (grundlegende und erweiterte Funktionen)
(2) Rechenhistorie anzeigen
(3) Rechenhistorie löschen
(4) Beenden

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
(11) letzte Rechnung wiederholen
```

## Technische Hinweise

- **Sprache**: Kommentare und Texte sind in deutscher Sprache gehalten
- **Architektur**: Modulare Trennung zwischen UI, Geschäftslogik und Datenmanagement
- **Kompatibilität**: .NET 8.0, plattformübergreifend
- **Dokumentationszweck**: Diese Datei dokumentiert die aktuelle Implementierung von `Program.cs` und verwandten Klassen

## Dateistruktur

- `Program.cs` — Hauptmenü und Anwendungseingang
- `MatheMenue.cs` — Mathematische Operationen  
- `WissenschaftsMenue.cs` — Erweiterte wissenschaftliche Funktionen
- `UIHelper.cs` — Zentrale UI-Interaktionen
- `EingabeHelper.cs` — Eingabevalidierung
- `Rechner.cs` — Berechnungslogik
- `HistoryManager.cs` — Persistente Rechenhistorie
- `Rechenwiederholung.cs` — Wiederholung der letzten Berechnung
- `Logger.cs` — Fehlerprotokollierung