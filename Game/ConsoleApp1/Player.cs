using System;
using System.Collections.Generic;

namespace Game
{
    public class Player : IPlayer
    {
        public string Name { get; private set; }
        public int Health { get; set; }
        public int MaxHealth { get; private set; }
        public IRoom CurrentRoom { get; set; }
        public List<string> Inventory { get; private set; }

        public Player(string name, int maxHealth = 100)
        {
            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Inventory = new List<string>();
        }
        
        public void DamageReceived(int amount)
        {
            Health = Math.Max(0, Health - amount);
            Console.WriteLine($"You took {amount} damage! Health: {Health}/{MaxHealth}");
        }
        
        public void Heal(int amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
            Console.WriteLine($"You healed {amount} HP! Health: {Health}/{MaxHealth}");
        }
    }
}