using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Application.Game
{
    public class GameEngine
    {
        private readonly Player _player;
        private readonly Encounters _encounters;
        private readonly Introduction _introduction;
        private readonly IDungeonLoader _dungeonLoader;
        private readonly ISaveService _saveService;
        private readonly IGameUI _ui;

        public GameEngine(
            Player player,
            Encounters encounters,
            Introduction introduction,
            IDungeonLoader dungeonLoader,
            ISaveService saveService,
            IGameUI ui)
        {
            _player = player;
            _encounters = encounters;
            _introduction = introduction;
            _dungeonLoader = dungeonLoader;
            _saveService = saveService;
            _ui = ui;
        }

        public void Run()
        {
            bool loadedSave = LoadOrNewGame();

            // A loaded game has already seen the intro
            if (!loadedSave)
            {
                _introduction.IntroMessage(_player.Name);
                _introduction.FirstEncounter();
            }

            int roomCount = _dungeonLoader.RoomCount;

            // Start from the saved room (1 for a new game) and play every room in rooms.json
            for (int roomNum = _player.CurrentRoom; roomNum <= roomCount; roomNum++)
            {
                var roomInfo = _dungeonLoader.GetRoomData(roomNum)
                    ?? throw new InvalidDataException($"rooms.json has no room number {roomNum}.");

                bool roomCleared = PlayRoom(roomInfo);

                if (!roomCleared)
                {
                    DisplayGameOver();
                    return;
                }

                // Room done: progress now points at the first enemy of the next room
                _player.CurrentRoom = roomNum + 1;
                _player.CurrentEnemyIndex = 0;

                // Show transition story if not the final room
                if (roomNum < roomCount && !string.IsNullOrEmpty(roomInfo.TransitionStory))
                {
                    DisplayTransition(roomInfo.TransitionStory);
                }
            }

            DisplayGameVictory();
        }

        // Returns true when a saved game was loaded
        private bool LoadOrNewGame()
        {
            if (_saveService.HasSaveGame())
            {
                _ui.Write("Saved game detected! Would you like to load your previous adventure (y/N)? ");
                var loadGame = _ui.ReadLine() ?? "N";

                if (loadGame.Trim().Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    if (_saveService.LoadGame())
                    {
                        return true;
                    }

                    _ui.WriteLine("The save file could not be read. Starting a new adventure instead.");
                    _ui.WaitForKey();
                }
            }

            SetupPlayer();
            return false;
        }

        private void SetupPlayer()
        {
            _ui.Clear();
            _ui.WriteLine("Console Dungeon!");
            _ui.WriteLine("----------------");
            _ui.Write("Enter your Name: ");

            // Pressing Enter gives an empty string, not null
            string? name = _ui.ReadLine();
            _player.Name = string.IsNullOrWhiteSpace(name) ? "Adventurer" : name.Trim();
        }

        // Returns false if the player dies in this room
        private bool PlayRoom(Room room)
        {
            List<Enemy> roomEnemies = _dungeonLoader.GetEnemiesForRoom(room.RoomNumber);

            // A loaded game may resume part-way through the room
            int enemyIndex = _player.CurrentEnemyIndex;
            int remaining = roomEnemies.Count - enemyIndex;

            _ui.Clear();
            _ui.WriteLine("==========================================");
            _ui.WriteLine($"       ROOM {room.RoomNumber}: {room.Title.ToUpper()}       ");
            _ui.WriteLine("==========================================");
            _ui.WriteLine(room.Theme);
            _ui.WriteLine();
            _ui.WriteLine($"There are {remaining} foul creatures waiting in the dark here...");
            _ui.WriteLine("Press any key to face them!");
            _ui.WaitForKey();

            // A while loop instead of foreach, so running away re-fights the same enemy
            while (enemyIndex < roomEnemies.Count)
            {
                // Keep progress up to date so saving in the Safe Alcove resumes at this enemy
                _player.CurrentRoom = room.RoomNumber;
                _player.CurrentEnemyIndex = enemyIndex;

                var enemy = roomEnemies[enemyIndex];

                switch (_encounters.Combat(enemy))
                {
                    case CombatResult.Died:
                        return false;

                    case CombatResult.Fled:
                        SafeHallway();
                        continue;

                    case CombatResult.Won:
                        _player.Coins += enemy.CoinReward;
                        _ui.WriteLine($"\nYou searched the fallen {enemy.Name} and collected {enemy.CoinReward} coins!");
                        _ui.WriteLine("Press any key to steel yourself for the next threat...");
                        _ui.WaitForKey();
                        enemyIndex++;
                        break;
                }
            }

            return true;
        }

        private void SafeHallway()
        {
            while (true)
            {
                _ui.Clear();
                _ui.WriteLine("==========================================");
                _ui.WriteLine("           THE SAFE ALCOVE                ");
                _ui.WriteLine("==========================================");
                _ui.WriteLine("You catch your breath in a quiet, shadowy nook.");
                _ui.WriteLine("A wandering merchant's stall and a warm hearth await you.");
                _ui.WriteLine();
                _ui.WriteLine($"Hero: {_player.Name}");
                _ui.WriteLine($"Health: {_player.Health}/{_player.MaxHealth} | Armor: {_player.ArmorValue} | Damage: {_player.Damage}");
                _ui.WriteLine($"Coins:  {_player.Coins}  | Potions: {_player.Potion}");
                _ui.WriteLine("------------------------------------------");
                _ui.WriteLine($" (1) Rest and Heal      (Cost: 15 Coins -> up to +25 HP, max {_player.MaxHealth})");
                _ui.WriteLine(" (2) Buy a Potion       (Cost: 10 Coins -> +1 Potion)");
                _ui.WriteLine(" (3) Sharpen Weapon     (Cost: 25 Coins -> +2 Damage)");
                _ui.WriteLine(" (4) Reinforce Armor    (Cost: 20 Coins -> +5 Armor)");
                _ui.WriteLine(" (5) Return to Dungeon Fight");
                _ui.WriteLine(" (6) Save Game");
                _ui.WriteLine("==========================================");
                _ui.Write("> ");

                switch (_ui.ReadLine()?.Trim())
                {
                    case "1":
                        if (_player.IsAtFullHealth)
                        {
                            // Don't charge for a rest that heals nothing
                            _ui.WriteLine($"\nYou are already at full health ({_player.MaxHealth}). Save your coins!");
                            _ui.WaitForKey();
                            break;
                        }

                        int healed = 0;
                        Buy(15, () => healed = _player.Heal(25),
                            () => $"You tend to your wounds by the warm hearth (+{healed} Health, now {_player.Health}/{_player.MaxHealth}).",
                            "You don't have enough coins! (Needs 15)");
                        break;

                    case "2":
                        Buy(10, () => _player.Potion++,
                            () => "You purchase a bubbling glass vial of red liquid (+1 Potion).",
                            "You don't have enough coins to buy a potion! (Needs 10)");
                        break;

                    case "3":
                        Buy(25, () => _player.Damage += 2,
                            () => $"You grind your weapon against the whetstone. It gleams with lethal intent! (Damage is now {_player.Damage})",
                            "You don't have enough coins to upgrade your weapon! (Needs 25)");
                        break;

                    case "4":
                        Buy(20, () => _player.ArmorValue += 5,
                            () => $"You rivet thick plates onto your gear. You feel much safer! (Armor is now {_player.ArmorValue})",
                            "You don't have enough coins to reinforce your armor! (Needs 20)");
                        break;

                    case "5":
                        _ui.WriteLine("\nYou grip your weapon tightly and head back toward the danger...");
                        _ui.WaitForKey();
                        return; // Back to combat

                    case "6":
                        _saveService.SaveGame(_player);
                        _ui.WriteLine("\nProgress successfully saved!");
                        _ui.WaitForKey();
                        break;

                    default:
                        _ui.WriteLine("\nInvalid choice. Choose 1 through 6.");
                        _ui.WaitForKey();
                        break;
                }
            }
        }

        // successMessage is a function so it can show stats after the upgrade is applied
        private void Buy(int cost, Action apply, Func<string> successMessage, string tooPoorMessage)
        {
            if (_player.Coins >= cost)
            {
                _player.Coins -= cost;
                apply();
                _ui.WriteLine($"\n{successMessage()}");
            }
            else
            {
                _ui.WriteLine($"\n{tooPoorMessage}");
            }
            _ui.WaitForKey();
        }

        private void DisplayTransition(string storyText)
        {
            _ui.Clear();
            _ui.WriteLine("==========================================");
            _ui.WriteLine("            DEEPER INTO THE DARK          ");
            _ui.WriteLine("==========================================");
            _ui.WriteLine();
            _ui.WriteLine(storyText);
            _ui.WriteLine();
            _ui.WriteLine("Press any key to push onward...");
            _ui.WaitForKey();
        }

        private void DisplayGameOver()
        {
            _ui.Clear();
            _ui.WriteLine("================================================");
            _ui.WriteLine("                  YOU HAVE DIED                 ");
            _ui.WriteLine("================================================");
            _ui.WriteLine($"Your journey ends here in the dark, {_player.Name}.");
            _ui.WaitForKey();
        }

        private void DisplayGameVictory()
        {
            _ui.Clear();
            _ui.WriteLine("================================================");
            _ui.WriteLine("                 VICTORY!                       ");
            _ui.WriteLine("================================================");
            _ui.WriteLine("The Dungeon Lord falls! Silence blankets the corridors.");
            _ui.WriteLine($"You emerge into the sunlight carrying {_player.Coins} coins, a true hero, {_player.Name}!");
            _ui.WaitForKey();
        }
    }
}
