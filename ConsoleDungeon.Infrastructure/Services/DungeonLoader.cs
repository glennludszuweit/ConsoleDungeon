using System.Text.Json;
using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Infrastructure.Services
{
    public class DungeonLoader : IDungeonLoader
    {
        private static readonly string DefaultDataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");

        private readonly string _dataDirectory;
        private List<Enemy> _allEnemies = [];
        private List<Room> _allRooms = [];

        // dataDirectory is optional so tests can point at their own files; DI uses the default
        public DungeonLoader(string? dataDirectory = null)
        {
            _dataDirectory = dataDirectory ?? DefaultDataDirectory;
            LoadData();
        }

        public void LoadData()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Without rooms and enemies there is no game, so fail loudly instead of
            // continuing with empty lists (which used to skip straight to victory).
            _allEnemies = LoadList<Enemy>("enemies.json", options);
            _allRooms = LoadList<Room>("rooms.json", options);
        }

        public int RoomCount => _allRooms.Count;

        private List<T> LoadList<T>(string fileName, JsonSerializerOptions options)
        {
            string path = Path.Combine(_dataDirectory, fileName);
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Game data file not found: {path}", path);
            }

            var items = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options);
            if (items == null || items.Count == 0)
            {
                throw new InvalidDataException($"Game data file is empty: {path}");
            }

            return items;
        }

        public List<Enemy> GetEnemiesForRoom(int roomNumber)
        {
            return [.. _allEnemies.Where(e => e.RoomLevel == roomNumber)];
        }

        public Room? GetRoomData(int roomNumber)
        {
            return _allRooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
        }
    }
}