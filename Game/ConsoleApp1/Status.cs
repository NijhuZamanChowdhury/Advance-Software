using System;
using System.Linq;

namespace Game
{
    public class Status : ICommand
    {
        public string Name => "status";
        public string Description => "Show your current status";

        public void Execute(GameClass game, string[] args)
        {
            Console.WriteLine($"\n--- Player Status ---");
            Console.WriteLine($"Health: {game.Player.Health}/{game.Player.MaxHealth}");
            Console.WriteLine($"Location: {game.Player.CurrentRoom.Name}");
            Console.WriteLine($"Inventory: {(game.Player.Inventory.Any() ? string.Join(", ", game.Player.Inventory) : "Empty")}");
        }
    }
}