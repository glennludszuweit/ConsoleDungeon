using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Tests.Fakes
{
    // Keeps the "save file" in memory as a copy of the player
    public class FakeSaveService : ISaveService
    {
        private readonly Player _livePlayer;

        public FakeSaveService(Player livePlayer, Player? existingSave = null)
        {
            _livePlayer = livePlayer;
            Saved = existingSave;
        }

        public Player? Saved { get; private set; }

        public bool HasSaveGame() => Saved != null;

        public void SaveGame(Player player) => Saved = Copy(player);

        public bool LoadGame()
        {
            if (Saved == null) return false;
            var s = Saved;
            _livePlayer.Name = s.Name;
            _livePlayer.Coins = s.Coins;
            _livePlayer.Health = s.Health;
            _livePlayer.MaxHealth = s.MaxHealth;
            _livePlayer.Damage = s.Damage;
            _livePlayer.WeaponValue = s.WeaponValue;
            _livePlayer.ArmorValue = s.ArmorValue;
            _livePlayer.Potion = s.Potion;
            _livePlayer.CurrentRoom = s.CurrentRoom;
            _livePlayer.CurrentEnemyIndex = s.CurrentEnemyIndex;
            return true;
        }

        private static Player Copy(Player p) => new()
        {
            Name = p.Name, Coins = p.Coins, Health = p.Health, MaxHealth = p.MaxHealth, Damage = p.Damage,
            WeaponValue = p.WeaponValue, ArmorValue = p.ArmorValue, Potion = p.Potion,
            CurrentRoom = p.CurrentRoom, CurrentEnemyIndex = p.CurrentEnemyIndex
        };
    }
}
