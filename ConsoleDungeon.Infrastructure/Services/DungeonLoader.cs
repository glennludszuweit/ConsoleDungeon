using System.Text.Json;
using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Infrastructure.Services
{
    public class DungeonLoader : IDungeonLoader
    {
        private static readonly string DataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
        private List<Enemy> _allEnemies = [];
        private List<Room> _allRooms = [];

        public DungeonLoader()
        {
            LoadData();
        }

        public void LoadData()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                string enemiesPath = Path.Combine(DataDirectory, "enemies.json");
                if (File.Exists(enemiesPath))
                {
                    string json = File.ReadAllText(enemiesPath);
                    _allEnemies = JsonSerializer.Deserialize<List<Enemy>>(json, options) ?? [];
                }

                string roomsPath = Path.Combine(DataDirectory, "rooms.json");
                if (File.Exists(roomsPath))
                {
                    string json = File.ReadAllText(roomsPath);
                    _allRooms = JsonSerializer.Deserialize<List<Room>>(json, options) ?? [];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading JSON files: {ex.Message}");
            }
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