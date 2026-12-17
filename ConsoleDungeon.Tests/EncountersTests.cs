using ConsoleDungeon.Application.Game;
using ConsoleDungeon.Domain.Models;
using ConsoleDungeon.Tests.Fakes;

namespace ConsoleDungeon.Tests
{
    public class EncountersTests
    {
        private static Encounters CreateEncounters(Player player, ScriptedUI ui) => new(player, ui, new Random(42));

        [Fact]
        public void Attack_that_kills_the_enemy_wins_without_paying_coins()
        {
            // Coins are paid by GameEngine; combat paying too was the double-reward bug
            var player = new Player { Damage = 10, WeaponValue = 0 };
            var ui = new ScriptedUI("A");

            var result = CreateEncounters(player, ui).Combat(new Enemy { Name = "Rat", Health = 5 });

            Assert.Equal(CombatResult.Won, result);
            Assert.Equal(0, player.Coins);
        }

        [Fact]
        public void Combat_does_not_change_the_enemy_passed_in()
        {
            var player = new Player { Damage = 10 };
            var enemy = new Enemy { Name = "Rat", Health = 5 };

            CreateEncounters(player, new ScriptedUI("A")).Combat(enemy);

            Assert.Equal(5, enemy.Health);
        }

        [Fact]
        public void Running_returns_fled()
        {
            var result = CreateEncounters(new Player(), new ScriptedUI("R")).Combat(new Enemy());

            Assert.Equal(CombatResult.Fled, result);
        }

        [Fact]
        public void Losing_all_health_returns_died_without_printing_the_death_screen()
        {
            var player = new Player { Health = 1, Damage = 0, WeaponValue = 0 };
            var ui = new ScriptedUI("A");

            var result = CreateEncounters(player, ui).Combat(new Enemy { Power = 5, Health = 100 });

            Assert.Equal(CombatResult.Died, result);
            Assert.DoesNotContain("YOU HAVE DIED", ui.Output);
        }

        [Fact]
        public void Healing_with_no_potions_does_not_give_the_enemy_a_free_hit()
        {
            var player = new Player { Health = 10, Potion = 0 };

            CreateEncounters(player, new ScriptedUI("H", "R")).Combat(new Enemy { Power = 5, Health = 100 });

            Assert.Equal(10, player.Health);
        }

        [Fact]
        public void Armor_absorbs_damage_before_health()
        {
            var player = new Player { Health = 10, ArmorValue = 100, Damage = 0, WeaponValue = 0 };

            CreateEncounters(player, new ScriptedUI("A", "R")).Combat(new Enemy { Power = 3, Health = 100 });

            Assert.Equal(10, player.Health);
            Assert.InRange(player.ArmorValue, 95, 97); // enemy hits for 3-5
        }

        [Fact]
        public void Invalid_input_is_rejected_without_an_enemy_turn()
        {
            var player = new Player { Health = 10 };
            var ui = new ScriptedUI("X", "R");

            CreateEncounters(player, ui).Combat(new Enemy { Power = 5, Health = 100 });

            Assert.Equal(10, player.Health);
            Assert.Contains("Invalid choice", ui.Output);
        }
    }
}
