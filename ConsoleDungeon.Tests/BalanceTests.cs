using ConsoleDungeon.Application.Game;
using ConsoleDungeon.Domain.Models;
using ConsoleDungeon.Infrastructure.Services;
using ConsoleDungeon.Tests.Fakes;

namespace ConsoleDungeon.Tests
{
    // Max health cap and the stronger Defend
    public class BalanceTests
    {
        private static Encounters CreateEncounters(Player player, ScriptedUI ui) => new(player, ui, new Random(42));

        private static GameEngine CreateEngine(Player player, ScriptedUI ui)
            => new(player, new Encounters(player, ui, new Random(42)), new Introduction(ui),
                   new FakeDungeonLoader().WithRoom(new Enemy { Health = 1, CoinReward = 0 }), new FakeSaveService(player), ui);

        [Theory]
        [InlineData(10, 5, 5, 15)]   // plenty of room: full heal
        [InlineData(23, 5, 2, 25)]   // stops at the cap
        [InlineData(25, 5, 0, 25)]   // already full
        public void Heal_never_goes_past_max_health(int health, int amount, int expectedHealed, int expectedHealth)
        {
            var player = new Player { Health = health, MaxHealth = 25 };

            int healed = player.Heal(amount);

            Assert.Equal(expectedHealed, healed);
            Assert.Equal(expectedHealth, player.Health);
        }

        [Fact]
        public void A_potion_heals_only_up_to_max_health()
        {
            // Armor soaks the enemy's hit so only the potion changes health
            var player = new Player { Health = 23, MaxHealth = 25, Potion = 1, ArmorValue = 100 };

            CreateEncounters(player, new ScriptedUI("H", "R")).Combat(new Enemy { Power = 1, Health = 100 });

            Assert.Equal(25, player.Health);
            Assert.Equal(0, player.Potion);
        }

        [Fact]
        public void A_potion_is_not_used_up_at_full_health()
        {
            var player = new Player { Health = 25, MaxHealth = 25, Potion = 3 };

            CreateEncounters(player, new ScriptedUI("H", "R")).Combat(new Enemy { Power = 5, Health = 100 });

            Assert.Equal(3, player.Potion);
            Assert.Equal(25, player.Health); // and the enemy got no free hit
        }

        [Fact]
        public void Defending_halves_the_enemy_hit()
        {
            var player = new Player { Health = 100, MaxHealth = 100, ArmorValue = 0 };

            CreateEncounters(player, new ScriptedUI("D", "R")).Combat(new Enemy { Power = 10, Health = 100 });

            // Enemy hits for 10-12, halved to 5-6
            Assert.InRange(player.Health, 94, 95);
        }

        [Fact]
        public void Resting_heals_only_up_to_max_health()
        {
            var player = new Player { Health = 10, MaxHealth = 25, Coins = 15 };

            CreateEngine(player, new ScriptedUI("Hero", "R", "1", "5", "A")).Run();

            Assert.Equal(25, player.Health);
            Assert.Equal(0, player.Coins);
        }

        [Fact]
        public void Resting_at_full_health_costs_nothing()
        {
            var player = new Player { Health = 25, MaxHealth = 25, Coins = 15 };

            CreateEngine(player, new ScriptedUI("Hero", "R", "1", "5", "A")).Run();

            Assert.Equal(15, player.Coins);
        }

        [Fact]
        public void Loading_an_old_save_with_too_much_health_caps_it()
        {
            string path = Path.Combine(Path.GetTempPath(), $"old-save-{Guid.NewGuid()}.json");
            File.WriteAllText(path, """{"Name":"Tony","Health":50}""");
            try
            {
                var player = new Player();
                Assert.True(new SaveService(player, path).LoadGame());
                Assert.Equal(25, player.Health);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
