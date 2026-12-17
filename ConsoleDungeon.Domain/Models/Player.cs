namespace ConsoleDungeon.Domain.Models
{
    public class Player
    {
        public string Name { get; set; } = "Adventurer";
        public int Coins { get; set; } = 0;
        public int Health { get; set; } = 10;
        public int MaxHealth { get; set; } = 25;
        public int Damage { get; set; } = 1;
        public int WeaponValue { get; set; } = 1;
        public int ArmorValue { get; set; } = 0;
        public int Potion { get; set; } = 5;

        // Dungeon progress, saved with the player so a loaded game resumes where it left off
        public int CurrentRoom { get; set; } = 1;
        public int CurrentEnemyIndex { get; set; } = 0;

        public bool IsAtFullHealth => Health >= MaxHealth;

        // Heals without going past MaxHealth. Returns how much health was actually restored.
        public int Heal(int amount)
        {
            int healed = Math.Clamp(MaxHealth - Health, 0, amount);
            Health += healed;
            return healed;
        }
    }
}