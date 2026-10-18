using System.Text.Json;
using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Infrastructure.Services
{
    public class SaveService : ISaveService
    {
        private static readonly string SavePath = Path.Combine(AppContext.BaseDirectory, "Data", "save-game.json");
        private readonly Player _player;

        public SaveService(Player player)
        {
            _player = player;
        }

        public bool HasSaveGame()
        {
            return File.Exists(SavePath);
        }

        public void SaveGame(Player player)
        {
            var serializedPlayer = JsonSerializer.Serialize(player);
            File.WriteAllText("Data/save-game.json", serializedPlayer);
        }

        public bool LoadGame()
        {
            try
            {
                if (HasSaveGame())
                {
                    string json = File.ReadAllText(SavePath);
                    var loadedPlayer = JsonSerializer.Deserialize<Player>(json);

                    if (loadedPlayer != null)
                    {
                        _player.Name = loadedPlayer.Name;
                        _player.Coins = loadedPlayer.Coins;
                        _player.Health = loadedPlayer.Health;
                        _player.Damage = loadedPlayer.Damage;
                        _player.WeaponValue = loadedPlayer.WeaponValue;
                        _player.ArmorValue = loadedPlayer.ArmorValue;
                        _player.Potion = loadedPlayer.Potion;

                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON files: {ex.Message}");
            }

            return false;
        }
    }
}