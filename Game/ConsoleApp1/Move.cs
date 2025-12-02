using System;

namespace Game
{
    public class Move : ICommand
    {
        public string Name => "move";
        public string Description => "Move in a direction (north/south/east/west)";
        
        public void Execute(GameClass game, string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("Move where? (north/south/east/west)");
                return;
            }
            
            if (!game.Player.CurrentRoom.IfExit())
            {
                Console.WriteLine("You must complete all challenges before leaving!");
                return;
            }