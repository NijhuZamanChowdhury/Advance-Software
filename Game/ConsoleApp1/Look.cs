using System;

namespace Game
{
    public class Look : ICommand
    {
        public string Name => "look";
        public string Description => "Look around the current room";

        public void Execute(GameClass game, string[] args)
        {
            Console.WriteLine($"\n=== {game.Player.CurrentRoom.Name} ===");
            Console.WriteLine(game.Player.CurrentRoom.Description);
            game.ShowChallenges();
            game.ShowExits();
        }
    }
}