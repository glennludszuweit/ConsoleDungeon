using ConsoleDungeon.Domain.Models;
using ConsoleDungeon.Infrastructure.Services;

namespace ConsoleDungeon.Tests
{
    public class InfrastructureTests : IDisposable
    {
        private readonly string _tempDir = Directory.CreateTempSubdirectory("ConsoleDungeonTests").FullName;

        public void Dispose() => Directory.Delete(_tempDir, recursive: true);

        [Fact]
        public void Save_then_load_restores_stats_and_progress()
        {
            string path = Path.Combine(_tempDir, "Data", "save-game.json");
            var original = new Player { Name = "Tony", Coins = 35, Health = 3, Potion = 1, CurrentRoom = 3, CurrentEnemyIndex = 2 };
            new SaveService(original, path).SaveGame(original);

            var loaded = new Player();
            bool ok = new SaveService(loaded, path).LoadGame();

            Assert.True(ok);
            Assert.Equal("Tony", loaded.Name);
            Assert.Equal(35, loaded.Coins);
            Assert.Equal(3, loaded.Health);
            Assert.Equal(3, loaded.CurrentRoom);
            Assert.Equal(2, loaded.CurrentEnemyIndex);
        }

        [Fact]
        public void A_corrupt_save_fails_to_load_instead_of_crashing()
        {
            string path = Path.Combine(_tempDir, "save-game.json");
            File.WriteAllText(path, "{ not json");

            Assert.False(new SaveService(new Player(), path).LoadGame());
        }

        [Fact]
        public void A_missing_data_file_throws()
        {
            Assert.Throws<FileNotFoundException>(() => new DungeonLoader(_tempDir));
        }

        [Fact]
        public void An_empty_data_file_throws()
        {
            File.WriteAllText(Path.Combine(_tempDir, "enemies.json"), "[]");
            File.WriteAllText(Path.Combine(_tempDir, "rooms.json"), "[]");

            Assert.Throws<InvalidDataException>(() => new DungeonLoader(_tempDir));
        }

        [Fact]
        public void The_shipped_game_data_is_valid()
        {
            // Uses the real Data folder copied next to the game
            var loader = new DungeonLoader();

            Assert.True(loader.RoomCount > 0);
            for (int room = 1; room <= loader.RoomCount; room++)
            {
                Assert.NotNull(loader.GetRoomData(room)); // rooms numbered 1..N with no gaps
                Assert.NotEmpty(loader.GetEnemiesForRoom(room));
            }
        }
    }
}
