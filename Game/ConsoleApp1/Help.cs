using System;
using System.Linq;

namespace Game
{
    public class Help : ICommand
    {
        public string Name => "help";
        public string Description => "Show available commands";

        public void Execute(GameClass game, string[] args)
        {
            Console.WriteLine("\n--- Available Commands ---");

            foreach (var cmd in game.Commands.Values.OrderBy(c => c.Name))
            {
                Console.WriteLine($"  {cmd.Name} - {cmd.Description}");
            }
        }
    }
}