# Copilot / AI-Agent Hinweise für dieses Repository

Kurz und konkret — was ein AI-Coding-Agent hier wissen muss, um sofort produktiv zu sein.

## Inhaltsverzeichnis
- [Projektübersicht](#projekt%C3%BCbersicht)
- [Build & Run](#build--run)
- [Architektur (Big picture)](#architektur-big-picture)
- [Konventionen & Patterns](#konventionen--patterns)
- [Bekannte Auffälligkeiten](#bekannte-auff%C3%A4lligkeiten)
- [Vorschläge für sichere Änderungen / PR-Ideen](#vorschl%C3%A4ge-f%C3%BCr-sichere-%C3%A4nderungen--pr-ideen)
- [Schnellreferenzen (wichtige Dateien)](#schnellreferenzen-wichtige-dateien)

---

## Projektübersicht
- Projekttyp: einfache .NET Console App
- Target framework: `net8.0`
- Hauptprojekt-Datei: `Konsolenrechner 2.0.csproj`

## Build & Run
- Build: `dotnet build "Konsolenrechner 2.0.csproj"`
- Run: `dotnet run --project "Konsolenrechner 2.0.csproj"`
- Ausgabe (Build-Artefakte): `bin/Debug/net8.0/`

Hinweis: Lokale Änderungen sollten vor einem PR mindestens mit `dotnet run` geprüft werden, um offensichtliche Laufzeitfehler zu vermeiden.

## Architektur (Big picture)
- UI / Menü: `Program.cs` — Konsoleninteraktion, Menüführung und Texte
- Eingabe-Validierung: `EingabeHelper.cs` — zentrale Eingabefunktionen (`EingabeInt`, `EingabeDouble`)
- Geschäftslogik / Berechnungen: `Rechner.cs` — statische Rechenmethoden (z. B. `Addiere`, `Subtrahiere`, `Multipliziere`, `Dividiere`, `Potenzieren`, `WurzelZiehen`)

Ziel: Trennung von Ein-/Ausgabe (UI) und Berechnungslogik beibehalten.

## Konventionen & Patterns
- Sprache: Deutsch — alle Konsolentexte und Kommentare möglichst auf Deutsch belassen.
- Statische Hilfsklassen: `Rechner` und `EingabeHelper` sind statisch; neue Hilfsfunktionen sollten diesem Muster folgen sofern sinnvoll.
- Änderungen an Rechenlogik → in `Rechner.cs`. Änderungen an Ein-/Ausgabe → in `Program.cs` oder `EingabeHelper.cs`.

## Bekannte Auffälligkeiten
- Menü in `Program.cs` zeigt aktuell nur Optionen 1–5 in der Liste, jedoch existiert `case "6"` (Wurzelziehen). Empfehlung: Menütext anpassen oder `case "6"` entfernen/überprüfen.
- Methodennamen enthalten gelegentlich Tippfehler (z. B. `Subrahiere` statt `Subtrahiere`). Solche Umbenennungen sollten projektweit koordiniert werden (API-Breaking).
- `WurzelZiehen(double a, double b)` verwendet intern `Math.Pow(a, 1.0 / b)`. Achtung: Bei `b == 0` Division durch Null; bei negativen `a` und geraden `b` entsteht `NaN`. Validierung kann in `EingabeHelper` oder `Rechner` ergänzt werden.

## Vorschläge für sichere Änderungen / PR-Ideen
- Dokumentation: Menü und Methoden besser dokumentieren (XML-Kommentare für öffentliche/zentralen Methoden).
- Menükonsistenz: Menüeinträge in `Program.cs` an die implementierten `case`-Blöcke anpassen.
- Kleine Refactorings: Wiederkehrende Muster (z. B. Abfrage "Zurück zum Menü? (j/n)") in Hilfsmethoden auslagern.
- Tests: Ein neues xUnit-Testprojekt für die `Rechner`-Methoden (nicht-invasiv, rein logische Tests).

## Quick references (wichtige Dateien)
- `Program.cs` — Menü & Ablauf
- `EingabeHelper.cs` — Eingabevalidation (EingabeInt, EingabeDouble)
- `Rechner.cs` — Rechenfunktionen
- `Konsolenrechner 2.0.csproj` — Projektdatei / Target framework

---

Wenn du möchtest, kann ich:
- das Menü in `Program.cs` sofort anpassen (Option 6 sichtbar machen),
- XML-Dokumentation für weitere Methoden ergänzen (z. B. `Mathemenue`, `ZurueckZumMenue`),
- ein kleines Testprojekt mit Unit-Tests für `Rechner` anlegen.

Sag kurz, welche dieser Aufgaben Priorität hat.
