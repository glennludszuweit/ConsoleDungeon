using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Tests.Fakes
{
    public class FakeDungeonLoader : IDungeonLoader
    {
        private readonly List<Room> _rooms = [];
        private readonly List<Enemy> _enemies = [];

        // Adds the next room (numbered from 1) holding the given enemies
        public FakeDungeonLoader WithRoom(params Enemy[] enemies)
        {
            int number = _rooms.Count + 1;
            _rooms.Add(new Room { RoomNumber = number, Title = $"Room {number}", Theme = "A test room." });
            foreach (var enemy in enemies)
            {
                enemy.RoomLevel = number;
                _enemies.Add(enemy);
            }
            return this;
        }

        public int RoomCount => _rooms.Count;
        public void LoadData() { }
        public List<Enemy> GetEnemiesForRoom(int roomNumber) => [.. _enemies.Where(e => e.RoomLevel == roomNumber)];
        public Room? GetRoomData(int roomNumber) => _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
    }
}
