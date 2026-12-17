using System.Text.RegularExpressions;
using ConsoleDungeon.Application.Game;
using ConsoleDungeon.Domain.Models;
using ConsoleDungeon.Tests.Fakes;

namespace ConsoleDungeon.Tests
{
    public class GameEngineTests
    {
        private static GameEngine CreateEngine(Player player, ScriptedUI ui, FakeDungeonLoader dungeon, FakeSaveService save)
            => new(player, new Encounters(player, ui, new Random(42)), new Introduction(ui), dungeon, save, ui);

        private static Enemy Weak(int coins = 0) => new() { Name = "Weakling", Health = 1, Power = 1, CoinReward = coins };

        [Fact]
        public void Clearing_every_room_pays_each_coin_reward_once_and_wins()
        {
            var player = new Player();
            var ui = new ScriptedUI("Hero", "A", "A");
            var dungeon = new FakeDungeonLoader().WithRoom(Weak(coins: 7)).WithRoom(Weak(coins: 7));

            CreateEngine(player, ui, dungeon, new FakeSaveService(player)).Run();

            Assert.Equal(14, player.Coins);
            Assert.Contains("VICTORY", ui.Output);
        }

        [Fact]
        public void Plays_as_many_rooms_as_the_dungeon_has()
        {
            var player = new Player();
            var ui = new ScriptedUI("Hero", "A", "A", "A");
            var dungeon = new FakeDungeonLoader().WithRoom(Weak()).WithRoom(Weak()).WithRoom(Weak());

            CreateEngine(player, ui, dungeon, new FakeSaveService(player)).Run();

            Assert.Contains("ROOM 3", ui.Output);
            Assert.Contains("VICTORY", ui.Output);
        }

        [Fact]
        public void A_blank_name_becomes_Adventurer()
        {
            var player = new Player();
            var ui = new ScriptedUI("   ", "A");

            CreateEngine(player, ui, new FakeDungeonLoader().WithRoom(Weak()), new FakeSaveService(player)).Run();

            Assert.Equal("Adventurer", player.Name);
        }

        [Fact]
        public void Dying_shows_the_death_screen_once()
        {
            var player = new Player { Health = 1, Damage = 0, WeaponValue = 0 };
            var ui = new ScriptedUI("Hero", "A");
            var dungeon = new FakeDungeonLoader().WithRoom(new Enemy { Power = 5, Health = 100 });

            CreateEngine(player, ui, dungeon, new FakeSaveService(player)).Run();

            Assert.Single(Regex.Matches(ui.Output, "YOU HAVE DIED"));
            Assert.DoesNotContain("VICTORY", ui.Output);
        }

        [Fact]
        public void Saving_in_the_alcove_records_the_current_room_and_enemy()
        {
            var player = new Player();
            // Kill enemy 0, flee enemy 1, save, go back and kill enemy 1
            var ui = new ScriptedUI("Hero", "A", "R", "6", "5", "A");
            var dungeon = new FakeDungeonLoader().WithRoom(Weak(), Weak());
            var save = new FakeSaveService(player);

            CreateEngine(player, ui, dungeon, save).Run();

            Assert.NotNull(save.Saved);
            Assert.Equal(1, save.Saved!.CurrentRoom);
            Assert.Equal(1, save.Saved.CurrentEnemyIndex);
        }

        [Fact]
        public void Loading_a_save_resumes_at_the_saved_enemy_and_skips_the_intro()
        {
            var player = new Player();
            var existingSave = new Player { Name = "Tony", CurrentRoom = 2, CurrentEnemyIndex = 1 };
            var ui = new ScriptedUI("y", "A");
            var dungeon = new FakeDungeonLoader()
                .WithRoom(Weak(coins: 1000))
                .WithRoom(Weak(coins: 1000), Weak(coins: 5));

            CreateEngine(player, ui, dungeon, new FakeSaveService(player, existingSave)).Run();

            Assert.Equal("Tony", player.Name);
            Assert.Equal(5, player.Coins); // only the last enemy of room 2 was fought
            Assert.DoesNotContain("GATES OF BLACKWOOD", ui.Output);
            Assert.Contains("VICTORY", ui.Output);
        }

        [Fact]
        public void Shop_refuses_purchases_the_player_cannot_afford()
        {
            var player = new Player { Coins = 5 };
            var ui = new ScriptedUI("Hero", "R", "2", "5", "A");

            CreateEngine(player, ui, new FakeDungeonLoader().WithRoom(Weak()), new FakeSaveService(player)).Run();

            Assert.Equal(5, player.Coins);
            Assert.Equal(5, player.Potion);
        }

        [Fact]
        public void Shop_charges_coins_and_applies_the_upgrade()
        {
            var player = new Player { Coins = 20, ArmorValue = 0 };
            var ui = new ScriptedUI("Hero", "R", "4", "5", "A");

            CreateEngine(player, ui, new FakeDungeonLoader().WithRoom(Weak()), new FakeSaveService(player)).Run();

            Assert.Equal(0, player.Coins);
            Assert.Equal(5, player.ArmorValue);
        }
    }
}
