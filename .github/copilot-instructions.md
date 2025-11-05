# Copilot / AI-Agent Hinweise für dieses Repository

Kurz und konkret — was ein AI-Coding-Agent hier wissen muss, um sofort produktiv zu sein.

- Projekttyp: einfache .NET Console App (Target: net8.0). Hauptprojekt-Datei: `Konsolenrechner 2.0.csproj`.
- Build / Run:
  - `dotnet build "Konsolenrechner 2.0.csproj"`
  - `dotnet run --project "Konsolenrechner 2.0.csproj"` (im Repo-Root oder Projektordner)
  - kompiliertes Programm findet man unter `bin/Debug/net8.0/`

- Architektur (Big picture):
  - UI / Menü: `Program.cs` — einfache Console-Interaktion, liest Auswahl, fragt Werte ab.
  - Validierung / Eingabe: `EingabeHelper.cs` — zentrale, wiederverwendbare Konsolen-Eingabelogik (EingabeInt, EingabeDouble).
  - Geschäftslogik / Berechnungen: `Rechner.cs` — statische Methoden (Addiere, Subrahiere, Multipliziere, Dividiere, Potenzieren, WurzelZiehen).

- Projekt-spezifische Konventionen / Patterns:
  - Methoden- und Kommentartexte sind auf Deutsch. Verwende deutsche Prompt-Texte beim Editieren.
  - Trennung UI vs. Logik: Änderungen an Rechenlogik gehören in `Rechner.cs`; Änderungen an Ein-/Ausgabe in `Program.cs` bzw. `EingabeHelper.cs`.
  - Statische Hilfsklassen: `Rechner` und `EingabeHelper` sind statisch — folge diesem Muster für neue Hilfsfunktionen.

- Wichtige, entdeckte Auffälligkeiten & Hinweise für Änderungen:
  - Menübeschriftung in `Program.cs` listet Optionen 1–5, aber es gibt einen `case "6"` (Wurzelziehen). Beim Anpassen des Menüs auf Konsistenz achten.
  - Methodennamen enthalten Tippfehler (z. B. `Subrahiere` statt `Subtrahiere`) — ändern nur, wenn Referenzen im ganzen Projekt angepasst werden.
  - `WurzelZiehen(double a, double b)` verwendet `Math.Pow(a, 1 / b)` — prüfen auf gewünschtes Verhalten (1/b ist korrekt bei double; bei int-Operationen auf Rundung achten).

- Tests & CI: Keine Tests vorhanden. Änderungen sollten lokal mit `dotnet run` geprüft werden.

- Vorschläge für AI-Pull-Requests (konkrete, sichere Änderungen):
  - Dokumentationsupdate: Ergänze das Menü in `Program.cs` (zeige Option 6) oder entferne `case "6"`.
  - Kleiner Refactor: Kapsle wiederkehrende Menü-Abfragen in Hilfsmethoden (keine Verhaltensänderung).
  - Unit-Tests: Erstelle xUnit-Tests für `Rechner`-Methoden in einem neuen Test-Projekt (falls erwünscht vom Maintainer).

- Quick references (Dateien):
  - `Program.cs` — Menü & Ablauf
  - `EingabeHelper.cs` — Input-Validation (EingabeInt, EingabeDouble)
  - `Rechner.cs` — Rechenfunktionen
  - `Konsolenrechner 2.0.csproj` — Projektdatei / Target framework

Wenn etwas unklar ist oder ich einen bestimmten Bereich (z. B. Tests oder Umbenennung von Methoden) anpassen soll, sage kurz welche Priorität das hat.
