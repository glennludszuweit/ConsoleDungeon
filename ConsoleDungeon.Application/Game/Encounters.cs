using ConsoleDungeon.Application.Interfaces;
using ConsoleDungeon.Domain.Models;

namespace ConsoleDungeon.Application.Game
{
    public class Encounters
    {
        private const int PotionHealAmount = 5;
        private const double DefendDamageMultiplier = 0.50; // Defending halves the enemy's hit

        private readonly Player _player;
        private readonly IGameUI _ui;
        private readonly Random _random;

        // random is optional so tests can pass a seeded one; DI uses the default
        public Encounters(Player player, IGameUI ui, Random? random = null)
        {
            _player = player;
            _ui = ui;
            _random = random ?? new Random();
        }

        // Fights one enemy. The enemy object is not modified, so templates loaded
        // from JSON can be passed in directly.
        public CombatResult Combat(Enemy enemy)
        {
            int enemyHealth = enemy.Health;

            while (enemyHealth > 0 && _player.Health > 0)
            {
                _ui.Clear();
                _ui.WriteLine($"Enemy: {enemy.Name} | Health: {enemyHealth} | Power: {enemy.Power}");
                _ui.WriteLine($"Hero:  {_player.Name} | Health: {_player.Health}/{_player.MaxHealth} | Armor: {_player.ArmorValue}");
                _ui.WriteLine();

                _ui.WriteLine("================================================");
                _ui.WriteLine("| (A) Attack - (D) Defend - (R) Run - (H) Heal |");
                _ui.WriteLine("================================================");
                _ui.WriteLine($"Potions: {_player.Potion} | Coins: {_player.Coins}");

                _ui.Write("> ");
                string? input = _ui.ReadLine()?.Trim().ToUpperInvariant();

                bool playerActed = true;
                bool isDefending = false;

                switch (input)
                {
                    case "A":
                        int playerDamage = _player.Damage + _player.WeaponValue + _random.Next(0, 3);
                        enemyHealth -= playerDamage;
                        _ui.WriteLine();
                        _ui.WriteLine($"You strike the {enemy.Name}, dealing {playerDamage} damage!");
                        break;

                    case "D":
                        isDefending = true;
                        _ui.WriteLine();
                        _ui.WriteLine("You raise your guard, bracing yourself for the incoming blow...");
                        break;

                    case "R":
                        _ui.WriteLine();
                        _ui.WriteLine("You successfully escape back up the corridor!");
                        _ui.WaitForKey();
                        return CombatResult.Fled;

                    case "H":
                        _ui.WriteLine();
                        if (_player.IsAtFullHealth)
                        {
                            // Don't waste a potion (or the turn) when there's nothing to heal
                            _ui.WriteLine($"You are already at full health ({_player.MaxHealth})!");
                            playerActed = false;
                        }
                        else if (_player.Potion > 0)
                        {
                            _player.Potion--;
                            int healed = _player.Heal(PotionHealAmount);
                            _ui.WriteLine($"You drink a potion and recover {healed} health! ({_player.Health}/{_player.MaxHealth})");
                        }
                        else
                        {
                            _ui.WriteLine("You search your pockets... but you are out of potions!");
                            playerActed = false;
                        }
                        break;

                    default:
                        _ui.WriteLine();
                        _ui.WriteLine("Invalid choice! Choose (A), (D), (R), or (H).");
                        playerActed = false;
                        break;
                }

                if (enemyHealth <= 0)
                {
                    _ui.WriteLine();
                    _ui.WriteLine($"With a final gasp, the {enemy.Name} collapses to the stone floor!");
                    // The coin reward is handed out by GameEngine from the enemy's CoinReward
                    return CombatResult.Won;
                }

                if (playerActed)
                {
                    EnemyAttack(enemy, isDefending);
                }

                _ui.WriteLine();
                _ui.WriteLine("Press any key to continue...");
                _ui.WaitForKey();
            }

            // Player died; GameEngine shows the game over screen
            return CombatResult.Died;
        }

        private void EnemyAttack(Enemy enemy, bool isDefending)
        {
            int enemyDamage = _random.Next(enemy.Power, enemy.Power + 3);
            _ui.WriteLine();

            if (isDefending)
            {
                int reducedDamage = (int)(enemyDamage * DefendDamageMultiplier);
                // Ensure at least 1 damage goes through if enemy power is > 0
                if (reducedDamage < 1 && enemyDamage > 0) reducedDamage = 1;

                _ui.WriteLine($"Your defense softens the blow! Enemy damage reduced from {enemyDamage} to {reducedDamage}.");
                enemyDamage = reducedDamage;
            }

            // Armor soaks up damage until it breaks, then the rest hits health
            if (_player.ArmorValue > 0 && _player.ArmorValue >= enemyDamage)
            {
                _player.ArmorValue -= enemyDamage;
                _ui.WriteLine($"Your armor absorbs the full attack! (Armor left: {_player.ArmorValue})");
            }
            else if (_player.ArmorValue > 0)
            {
                int leftoverDamage = enemyDamage - _player.ArmorValue;
                _ui.WriteLine($"Your armor absorbs {_player.ArmorValue} damage before breaking! The remaining {leftoverDamage} damage strikes your flesh.");
                _player.ArmorValue = 0;
                _player.Health -= leftoverDamage;
            }
            else
            {
                _player.Health -= enemyDamage;
                _ui.WriteLine($"The {enemy.Name} strikes you directly, dealing {enemyDamage} damage to your health!");
            }
        }
    }
}
