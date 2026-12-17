# 🗡️ Console Dungeon: Adventurer's Manual

Welcome, traveler, to **Console Dungeon**—a classic, terminal-driven text RPG where every choice could be your last. Steeped in dark fantasy and perilous encounters, your survival depends entirely on your wit, your blade, and your supplies.

---

## 📜 The Lore: The Gates of Blackwood

The heavy iron portcullis slams shut behind you, echoing through the damp, torch-lit stone corridors. The air smells of old dust and forgotten blood. You clutch your weapon, knowing there is only one way out: **deeper into the dark**. 

You must descend through **5 treacherous rooms**, each more dangerous than the last, facing grotesque beasts, managing scarce resources, and ultimately fighting your way to freedom—or a permanent grave.

---

## 🚪 How to Play

1. Download the `.zip` file from the latest release on the [Releases](../../releases) page and unzip it.
2. Open the `ConsoleDungeon` folder and run `ConsoleDungeon.exe`. No .NET install is needed.

Keep the `Data` folder next to `ConsoleDungeon.exe`: it holds the dungeon's rooms and monsters, and your save game. Windows may show a SmartScreen warning because the game isn't signed: choose **More info**, then **Run anyway**.

---

## 🎮 Core Gameplay & Mechanics

As you navigate the dungeon, you will manage your hero's vital statistics and make split-second survival decisions during combat:

### 🛡️ Hero Attributes
* **Name & Health (`HP`):** Your life force. You start wounded at 10 HP and can heal up to a maximum of 25. If it drops to zero, your journey ends in the dark.
* **Weapon Value & Damage:** Combine your base strength and weapon tier to strike down foes.
* **Armor Value:** Absorbs incoming enemy blows before damage reaches your flesh. Once it's worn away, every hit lands on your health.
* **Potions:** Rare healing draughts that restore 5 HP mid-combat. You start with 5.
* **Coins:** Gold scavenged from fallen enemies. Each beast drops its own reward, and the deeper you go, the richer the spoils.

### ⚔️ Combat Actions
When ambushed by the dungeon's denizens, you can choose from four core commands each turn:
1. **(A) Attack:** Strike the enemy using your combined damage and weapon power, plus a touch of randomized tactical variance.
2. **(D) Defend:** Raise your guard to **halve** the enemy's next blow.
3. **(R) Run:** Flee back up the corridor to the Safe Alcove. The beast waits for you: when you return, you face the same foe again.
4. **(H) Heal:** Drink a potion to recover 5 HP. You won't waste a potion, or your turn, if you're already at full health.

### 🔥 The Safe Alcove
Running from a fight brings you to a quiet nook with a warm hearth and a wandering merchant. Spend your coins wisely:

| Option | Cost | Effect |
|---|---|---|
| Rest and Heal | 15 coins | Up to +25 HP (never past your maximum of 25) |
| Buy a Potion | 10 coins | +1 Potion |
| Sharpen Weapon | 25 coins | +2 Damage |
| Reinforce Armor | 20 coins | +5 Armor |

Resting is free of charge if you're already at full health: the merchant won't take coins for nothing.

### 💾 Saving Your Adventure
Choose **Save Game** in the Safe Alcove to record your hero and exactly where you are in the dungeon: the room and the beast you fled from. The next time you start the game, answer **y** to load it. You'll skip the introduction and return straight to that fight.

---

## 💻 Developer & Technical Note

Are you a programmer or reviewer looking to inspect how this game is built under the hood? 

This game is powered by a modern .NET C# architecture featuring **Dependency Injection**, **JSON-driven world building**, clean separation of concerns, and an **xUnit test suite** that plays the game with scripted input. You can explore the full codebase breakdown, tech stack requirements, and execution instructions in the [CODEBASE.md](./CODEBASE.md) file.

---
*May your blade stay sharp and your potions stay full.*