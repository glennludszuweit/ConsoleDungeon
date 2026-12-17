# Console Dungeon 🗡️

**Console Dungeon** is a text-based, terminal-driven dungeon crawler built from scratch in **C#** using a robust **Clean Architecture** pattern.

This project was developed to showcase a strong command of **core C# fundamentals**, **Object-Oriented Programming (OOP) principles**, and **modern .NET application architecture** (including built-in Dependency Injection, JSON data parsing and unit testing).

---

## 🚀 Key C# & Architectural Concepts Demonstrated

Beyond just being a retro text adventure, this codebase serves as a portfolio piece demonstrating professional software engineering practices in .NET:

* **Clean Architecture & Separation of Concerns:** Strictly decoupled into layers (`Domain`, `Application`, `Infrastructure`, and `Presentation`). The game logic never touches `System.Console` directly: all input and output goes through an `IGameUI` interface, so the same engine could run in a terminal, a browser or a test.
* **Modern Dependency Injection (DI):** Uses `Microsoft.Extensions.Hosting` and `Microsoft.Extensions.DependencyInjection` to wire up every component via constructor injection.
* **Service Lifetimes (`AddSingleton` vs `AddTransient`):** Shared state (the `Player`, the loaded dungeon data and the console UI) is registered as a `Singleton`, while stateless services such as the save service and the combat system are `Transient`.
* **Control Flow & Game Loops:** Uses `while` loops for continuous dungeon exploration and `switch` statements to handle player choices, the safe-zone shop and combat outcomes (`CombatResult.Won`, `Fled`, `Died`).
* **File I/O & Serialization:** Reads the dungeon (`rooms.json`, `enemies.json`) and saves and loads player progress (`save-game.json`) with `System.Text.Json` in the Infrastructure layer. Missing or empty data files fail with a clear error message instead of a broken game.
* **Encapsulation & State Mutation:** Uses properties to track and modify player metrics such as health, armor, weapon damage, potions, gold and dungeon progress.
* **Unit Testing:** An xUnit test project drives full games through a scripted `IGameUI` and in-memory fakes, covering combat, the shop, saving and loading, and the validity of the shipped game data.

---

## 📂 Project Structure (Clean Architecture)

```text
ConsoleDungeon/
│
├── ConsoleDungeon.Domain/            # Core entities, no dependencies
│   └── Models/                       # Player, Enemy and Room
│
├── ConsoleDungeon.Application/       # Game logic and use cases
│   ├── Game/
│   │   ├── GameEngine.cs             # Main game loop, rooms, safe alcove shop
│   │   ├── Encounters.cs             # Turn-based combat
│   │   ├── CombatResult.cs           # Won / Fled / Died
│   │   └── Introduction.cs           # Opening story screens
│   └── Interfaces/                   # IGameUI, IDungeonLoader, ISaveService
│
├── ConsoleDungeon.Infrastructure/    # External concerns and data access
│   └── Services/
│       ├── DungeonLoader.cs          # Loads rooms.json and enemies.json
│       └── SaveService.cs            # Saves and loads save-game.json
│
├── ConsoleDungeon.Presentation/      # Entry point and user interface
│   ├── Program.cs                    # DI host configuration and app bootstrapper
│   ├── ConsoleGameUI.cs              # IGameUI implemented with System.Console
│   └── Data/                         # rooms.json and enemies.json (game content)
│
└── ConsoleDungeon.Tests/             # xUnit tests
    ├── EncountersTests.cs
    ├── GameEngineTests.cs
    ├── InfrastructureTests.cs
    └── Fakes/                        # ScriptedUI, FakeDungeonLoader, FakeSaveService
```

The dungeon itself is data-driven: add a room to `rooms.json` and give it enemies in `enemies.json` (matching `RoomLevel`), and the game plays it with no code changes.

## 🛠️ Tech Stack & Requirements

* **Language:** C# on **.NET 10** (requires the .NET 10 SDK)
* **Core Libraries & NuGet Packages:**
  * `Microsoft.Extensions.Hosting` (application hosting and the built-in DI container)
  * `System.Text.Json` (parsing room and enemy data, and save games)
  * `xUnit` (unit tests)

## 🏃‍♂️ How to Run & Build

### 1. Run Locally via CLI
Open a terminal in the solution root and restore dependencies:

```bash
dotnet restore
```

Then run the game:

```bash
dotnet run --project ConsoleDungeon.Presentation
```

### 2. Run the Tests

```bash
dotnet test
```

### 3. Build a Standalone Executable (`.exe`)
To package the game into a self-contained, single-file executable, run this from the solution root:

```bash
dotnet publish ConsoleDungeon.Presentation -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
```

This creates a `publish` folder containing `ConsoleDungeon.Presentation.exe` and a `Data` folder with `rooms.json` and `enemies.json`. The data files are copied automatically, but they must stay in a `Data` folder next to the `.exe`, so share the whole `publish` folder (for example zipped in a GitHub Release). The `publish` folder is ignored by git.

Save games are written to `Data/save-game.json` next to the executable and are also ignored by git.

Created as a demonstration of foundational and intermediate C# engineering capabilities.
