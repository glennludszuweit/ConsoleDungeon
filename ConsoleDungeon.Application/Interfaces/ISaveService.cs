using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Application.Interfaces
{
    public interface ISaveService
    {
        bool HasSaveGame();
        void SaveGame(Player player);
        bool LoadGame();
    }
}