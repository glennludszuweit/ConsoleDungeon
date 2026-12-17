using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Application.Interfaces
{
    public interface IDungeonLoader
    {
        void LoadData();
        int RoomCount { get; }
        List<Enemy> GetEnemiesForRoom(int roomNumber);
        Room? GetRoomData(int roomNumber);
    }
}