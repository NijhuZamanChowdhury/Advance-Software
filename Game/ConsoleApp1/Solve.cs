using System;
using System.Linq;

namespace Game
{
    public class Solve : ICommand
    {
        public string Name => "solve";
        public string Description => "Solve a puzzle with your answer";

        public void Execute(GameClass game, string[] args)
        {
            var puzzle = game.Player.CurrentRoom.Challenges
                .OfType<Puzzle>()
                .FirstOrDefault(c => !c.IsCompleted);

            if (puzzle == null)
            {
                Console.WriteLine("No puzzles to solve!");
                return;
            }

            if (args.Length < 1)
            {
                Console.WriteLine("Provide your answer: solve [number]");
                return;
            }

            var result = puzzle.Attempt(args[0], game.Player);
            Console.WriteLine(result.Message);

            if (result.Damage > 0)
            {
                game.Player.TakeDamage(result.Damage);
            }
        }
    }
}