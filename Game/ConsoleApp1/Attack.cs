using System;
using System.Linq;

namespace Game
{
    public class Attack : ICommand
    {
        public string Name => "attack";
        public string Description => "Attack an enemy";

        public void Execute(GameClass game, string[] args)
        {
            var enemy = game.Player.CurrentRoom.Challenges
                .OfType<Enemy>()
                .FirstOrDefault(c => !c.IsCompleted);

            if (enemy == null)
            {
                Console.WriteLine("No enemies to attack!");
                return;
            }

            var result = enemy.Attempt("attack", game.Player);
            Console.WriteLine(result.Message);

            if (result.Damage > 0)
            {
                game.Player.TakeDamage(result.Damage);
            }
        }
    }
}