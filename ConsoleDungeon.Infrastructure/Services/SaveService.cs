using System.Text.Json;
using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Infrastructure.Services
{
    public class SaveService : ISaveService
    {
        private static readonly string DefaultSavePath = Path.Combine(AppContext.BaseDirectory, "Data", "save-game.json");

        private readonly Player _player;
        private readonly string _savePath;

        // savePath is optional so tests can use a temp file; DI uses the default
        public SaveService(Player player, string? savePath = null)
        {
            _player = player;
            _savePath = savePath ?? DefaultSavePath;
        }

        public bool HasSaveGame()
        {
            return File.Exists(_savePath);
        }

        public void SaveGame(Player player)
        {
            var serializedPlayer = JsonSerializer.Serialize(player);
            Directory.CreateDirectory(Path.GetDirectoryName(_savePath)!);
            File.WriteAllText(_savePath, serializedPlayer);
        }

        // Copies the saved values into the shared Player. Returns false if there is
        // no save or it can't be read; the caller decides what to tell the player.
        public bool LoadGame()
        {
            if (!HasSaveGame()) return false;

            Player? loadedPlayer;
            try
            {
                loadedPlayer = JsonSerializer.Deserialize<Player>(File.ReadAllText(_savePath));
            }
            catch (Exception ex) when (ex is IOException or JsonException)
            {
                return false;
            }

            if (loadedPlayer == null) return false;

            _player.Name = loadedPlayer.Name;
            _player.Coins = loadedPlayer.Coins;
            _player.MaxHealth = loadedPlayer.MaxHealth;
            // Saves from before the health cap can hold more than MaxHealth
            _player.Health = Math.Min(loadedPlayer.Health, loadedPlayer.MaxHealth);
            _player.Damage = loadedPlayer.Damage;
            _player.WeaponValue = loadedPlayer.WeaponValue;
            _player.ArmorValue = loadedPlayer.ArmorValue;
            _player.Potion = loadedPlayer.Potion;
            _player.CurrentRoom = loadedPlayer.CurrentRoom;
            _player.CurrentEnemyIndex = loadedPlayer.CurrentEnemyIndex;

            return true;
        }
    }
}
