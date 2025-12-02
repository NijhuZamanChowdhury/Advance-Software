using System.Collections.Generic;

namespace Game
{
    public interface IPlayer
    {
        string Name { get; }
        int Health { get; set; }
        int MaxHealth { get; }
        IRoom CurrentRoom { get; set; }
        List<string> Inventory { get; }
        void DamageReceived(int amount);
        void Heal(int amount);
    }
}