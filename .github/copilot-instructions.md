# 🚀 Copilot / AI-Agent Hinweise für Konsolenrechner 3.0

**V3.0 Revolution**: Modulare Architektur, Settings System, Clean Code Principles - was ein AI-Coding-Agent für dieses professionelle Repository wissen muss.

## 📋 Inhaltsverzeichnis
- [🎯 V3.0 Projektübersicht](#-v30-projekt%C3%BCbersicht)
- [⚙️ Build & Run](#-build--run)
- [🏗️ V3.0 Modular Architecture](#-v30-modular-architecture)
- [📖 V3.0 Konventionen & Patterns](#-v30-konventionen--patterns)
- [⚠️ Migration V2.0 → V3.0](#-migration-v20--v30)
- [🔮 V3.1+ Roadmap & PR-Ideen](#-v31-roadmap--pr-ideen)
- [📚 V3.0 Schnellreferenzen](#-v30-schnellreferenzen)

---

## 🎯 V3.0 Projektübersicht
- **Projekttyp**: Professionelle .NET Console App mit Clean Code Architecture
- **Target Framework**: `net8.0` 
- **Hauptprojekt-Datei**: `Konsolenrechner 2.0.csproj`
- **V3.0 Features**: JSON Settings System, Live Theme Switching, Modular Design
- **Architektur**: Clean Code mit Dependency Injection und Single Responsibility

## ⚙️ Build & Run
```bash
# V3.0 Standard-Workflow
dotnet build "Konsolenrechner 2.0.csproj"          # Build
dotnet run --project "Konsolenrechner 2.0.csproj"  # Run mit V3.0 Settings

# V3.0 Testing
dotnet run                                          # Automatisches config/settings.json Setup
# Teste Settings: 5 → 1 (Theme wechseln)
# Teste Live Colors: Dark/Light/Hacker Themes

# Ausgabe-Verzeichnis
bin/Debug/net8.0/                                  # Build-Artefakte
```

**V3.0 Besonderheit**: Beim ersten Start wird automatisch `config/settings.json` mit Standard-Themes erstellt. Live Theme-Switching funktioniert ohne Neustart.

## 🏗️ V3.0 Modular Architecture

### 🎯 V3.0 Transformation (Clean Code Revolution)
```
V2.0: Program.cs (421 Zeilen) - Monolithisch
    ↓
V3.0: Modulare Architektur (73% Komplexitätsreduktion)
```

### 📁 V3.0 Struktur
```
src/                                    # Quellcode-Organisation
├── Program.cs (110 Zeilen)           # Minimal Entry Point
├── MainMenu.cs (280 Zeilen)          # Navigation Hub  
├── SettingsMenu.cs (280 Zeilen)      # Settings UI
├── SettingsManager.cs                 # JSON Configuration Core
├── Rechner.cs                         # Mathematical Operations
├── EingabeHelper.cs                   # Input Validation
└── ... (weitere Business Logic)

config/
└── settings.json                      # V3.0 Persistent Configuration
```

### 🔗 V3.0 Dependency Flow
```
Program.cs → MainMenu.cs → SettingsManager.cs → config/settings.json
           ↓            ↓                     ↓
           HistoryMgr   SettingsMenu.cs      Console.Colors (Live Themes)
           ↓            ↓
           Logger.cs    MatheMenue.cs → Rechner.cs
                       ↓              ↓
                       WissenschaftsM  EingabeHelper.cs
```

**V3.0 Prinzipien**: Single Responsibility, Dependency Injection, Clean Architecture

## 📖 V3.0 Konventionen & Patterns

### 🌍 Sprache & Lokalisierung
- **Deutsch**: Basis-Sprache für Konsolentexte und Kommentare
- **Multilingual**: 5 Sprachen via `lang/*.json` (de/en/es/fr/zh)
- **Settings**: JSON-Property-Namen englisch, UI-Texte lokalisiert

### 🏗️ Clean Code Patterns (V3.0)
- **Single Responsibility**: Jede Klasse hat einen einzigen Zweck
- **Dependency Injection**: Constructor-Parameter für Manager-Dependencies
- **Static Utilities**: `Rechner.cs`, `EingabeHelper.cs` bleiben statisch
- **Settings Management**: Nur über `SettingsManager.cs`, nie direkte JSON-Zugriffe

### 🎯 Code-Änderungs-Matrix
| Änderung | Ziel-Datei | Pattern |
|----------|------------|---------|
| **Rechenlogik** | `Rechner.cs` | Statische Methoden |
| **Eingabe-Validierung** | `EingabeHelper.cs` | Statische Validatoren |
| **Navigation** | `MainMenu.cs` | Instance-Methoden + DI |
| **Settings UI** | `SettingsMenu.cs` | Instance-Methoden |
| **JSON Config** | `SettingsManager.cs` | Statische Utilities |
| **Themes/Colors** | `SettingsManager.cs` | Console.Colors Integration |

### 🔧 V3.0 Design Patterns
- **Factory Pattern**: `SettingsManager.CreateDefault()`
- **Strategy Pattern**: Theme-Switching in `SettingsManager`
- **Template Method**: Menu-Navigation in `MainMenu`/`SettingsMenu`

## ⚠️ Migration V2.0 → V3.0

### ✅ Erfolgreich Migriert
- **Monolithische Program.cs** → Modulare `MainMenu.cs` + `SettingsMenu.cs`
- **Hardcoded Settings** → JSON-basierte `config/settings.json`
- **Statische Themes** → Live Theme-Switching mit `Console.Colors`
- **Enge Kopplung** → Dependency Injection Pattern

### 🚧 Bekannte Legacy-Aspekte
- **Methodennamen**: Einige Typos (`Subrahiere` → `Subtrahiere`) für API-Kompatibilität beibehalten
- **Math Validation**: `WurzelZiehen()` nutzt `Math.Pow(a, 1.0/b)` - bei `b=0` oder negativen Wurzeln NaN möglich
- **File Organization**: Manche Klassen noch in Root (werden nach `src/` verschoben)

### 💡 V3.0 Verbesserungen
- **Error Handling**: Comprehensive Try-Catch in allen Settings-Operationen
- **Live Updates**: Theme-Changes ohne Application-Restart
- **Extensibility**: JSON-basierte Konfiguration für einfache Theme-Erweiterung

## 🔮 V3.1+ Roadmap & PR-Ideen

### 🎯 V3.1 - Enhanced Settings (Q1 2025)
```csharp
// Erweiterte Settings-Kategorien
public class MathSettings {
    public int DecimalPlaces { get; set; } = 2;
    public bool UseScientificNotation { get; set; } = false;
    public string NumberFormat { get; set; } = "de-DE";
}

public class UISettings {
    public bool ShowAnimations { get; set; } = false;
    public int MenuTimeout { get; set; } = 0;
    public bool ClearScreenBetweenMenus { get; set; } = true;
}
```

### 🏗️ V3.2 - Plugin Architecture (Q2 2025)
```csharp
// Plugin System für Custom Calculator Functions
public interface ICalculatorPlugin {
    string Name { get; }
    string[] SupportedOperations { get; }
    double Execute(string operation, params double[] parameters);
}
```

### 🌐 V4.0 - Web Integration (Q3 2025)
- **Blazor WebAssembly**: Web-Port der Console App
- **API Integration**: REST-Endpoints für Calculator-Functions
- **Cloud Settings**: Synchronisation zwischen Desktop/Web

### 🧪 Sichere PR-Ideen (Sofort)
- **Unit Tests**: xUnit-Projekt für `Rechner.cs`-Methoden
- **Enhanced Validation**: Bessere Math-Input-Validation
- **Documentation**: Vollständige XML-Docs für alle Public APIs
- **Performance**: JSON-Caching für Settings
- **Accessibility**: Screen-Reader-Support für Console-Output

## 📚 V3.0 Schnellreferenzen

### 🎛️ Core Classes (V3.0)
| Datei | Zweck | Zeilen | Status |
|-------|-------|--------|--------|
| `src/Program.cs` | Minimal Entry Point | 110 | ✅ V3.0 Refactored |
| `src/MainMenu.cs` | Navigation Hub | 280 | 🆕 V3.0 New |
| `src/SettingsMenu.cs` | Settings UI Management | 280 | 🆕 V3.0 New |
| `src/SettingsManager.cs` | JSON Configuration System | 525 | 🆕 V3.0 New |
| `src/Rechner.cs` | Mathematical Operations | 220 | ✅ Legacy + XML-Docs |
| `src/EingabeHelper.cs` | Input Validation | 200 | ✅ Legacy + XML-Docs |

### ⚙️ Settings System (V3.0)
```json
// config/settings.json - V3.0 Configuration
{
  "themes": [
    { "name": "dark", "foreground": "White", "background": "Black", ... },
    { "name": "light", "foreground": "Black", "background": "White", ... },
    { "name": "hacker", "foreground": "Green", "background": "Black", ... }
  ],
  "selectedTheme": "hacker",
  "display": { "fontSize": 12, "showLineNumbers": true },
  "user": { "language": "de", "username": "User" },
  "history": { "maxEntries": 100, "autoSave": true }
}
```

### 🚀 Quick Actions (V3.0)
```bash
# Entwickler-Workflow
git checkout feature/v3-enhancement          # Feature Branch
dotnet run --project "Konsolenrechner 2.0.csproj"  # Live Testing
# Test V3.0: Menu → (5) Einstellungen → (1) Theme wechseln
git add . && git commit -m "feat: enhance settings system"

# V3.0 Settings Development
- Settings ändern: `src/SettingsManager.cs`
- UI erweitern: `src/SettingsMenu.cs` 
- Navigation anpassen: `src/MainMenu.cs`
- Themes hinzufügen: `config/settings.json`
```

### 📊 V3.0 Architecture Quality
- **Code Reduktion**: Program.cs von 421 → 110 Zeilen (-73%)
- **XML Documentation**: 140+ professionelle Kommentare
- **Clean Code**: Single Responsibility + Dependency Injection
- **Live Configuration**: Theme-Switching ohne Restart
- **JSON Persistence**: Automatic settings backup & validation

---

## 🎯 Immediate Action Items

**Wenn du V3.0 erweitern möchtest:**

### 🔥 High Priority (V3.1)
- **Enhanced Math Settings**: Decimal places, number formatting
- **Advanced Themes**: Custom color schemes, font settings
- **Input History**: Previous calculations quick access
- **Export Features**: CSV/JSON export für calculation history

### 🌟 Medium Priority (V3.2)
- **Plugin Architecture**: Custom calculator functions
- **Performance Optimization**: Settings caching, async I/O
- **Accessibility**: Screen reader support, keyboard shortcuts
- **Unit Testing**: Complete test coverage für all modules

### 🚀 Long Term (V4.0)
- **Web Integration**: Blazor WebAssembly port
- **Cloud Sync**: Settings synchronization across devices
- **Mobile Apps**: Cross-platform calculator apps
- **AI Integration**: Natural language math queries

**Aktuelle V3.0 ist produktionsreif mit professioneller Clean Code Architektur! 🎉**
