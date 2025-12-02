using System;
using System.Collections.Generic;
using System.Linq;

namespace Game
{
    public class GameClass
    {
        public IPlayer Player { get; private set; }
        public Dictionary<string, ICommand> Commands { get; private set; }
        private bool isRunning;

        public GameClass(string playerName)
        {
            Player = new Player(playerName);
            Commands = new Dictionary<string, ICommand>();
            InitializeCommands();
            InitializeWorld();
        }

        private void InitializeCommands()
        {
            var commands = new ICommand[]
            {
                new Move(),
                new Attack(),
                new Solve(),
                new Look(),
                new Status(),
                new Help()
            };

            foreach (var cmd in commands)
            {
                Commands[cmd.Name] = cmd;
            }
        }

        private void InitializeWorld()
        {
            var puzzle1 = new Puzzle("What is 15 + 27?", 42, 3);
            var enemy1 = new Enemy("Goblin", 50, 12);
            var puzzle2 = new Puzzle("What is 8 * 7?", 56, 2);
            var enemy2 = new Enemy("Dark Knight", 80, 20);
            var puzzle3 = new Puzzle("What is 100 - 37?", 63, 3);
            var enemy3 = new Enemy("Dragon", 120, 25);

            var entrance = new SkillRoom(
                "Entrance Hall",
                "You stand in a grand entrance hall. Ancient symbols glow on the walls forming a mysterious puzzle.",
                puzzle1
            );

            var armory = new PhysicalRoom(
                "The Armory",
                "Weapons line the walls. A vicious goblin blocks your path, growling menacingly!",
                enemy1
            );

            var library = new SkillRoom(
                "Ancient Library",
                "Dusty tomes surround you. A glowing puzzle hovers in mid-air, blocking the doorway.",
                puzzle2
            );

            var throne = new UltimateRoom(
                "Throne Room",
                "The throne room of the Dark Lord! A puzzle glows on the floor, and a Dark Knight stands ready to fight!",
                puzzle3,
                enemy2
            );

            var treasury = new PhysicalRoom(
                "Dragon's Treasury",
                "Mountains of gold glitter before you, but a massive dragon bars your escape!",
                enemy3
            );

            entrance.AddExit(Direction.North, armory);
            armory.AddExit(Direction.South, entrance);
            armory.AddExit(Direction.East, library);
            library.AddExit(Direction.West, armory);
            library.AddExit(Direction.North, throne);
            throne.AddExit(Direction.South, library);
            throne.AddExit(Direction.East, treasury);
            treasury.AddExit(Direction.West, throne);

            Player.CurrentRoom = entrance;
        }

        public void Start()
        {
            Console.WriteLine("=== DUNGEON QUEST ===");
            Console.WriteLine($"Welcome, {Player.Name}!");
            Console.WriteLine("Navigate the dungeon, defeat enemies, and solve puzzles to escape!");
            Console.WriteLine("Type 'help' for commands.\n");

            Console.WriteLine($"=== {Player.CurrentRoom.Name} ===");
            Console.WriteLine(Player.CurrentRoom.Description);
            ShowChallenges();
            ShowExits();

            isRunning = true;
            GameLoop();
        }

        private void GameLoop()
        {
            while (isRunning)
            {
                if (Player.Health <= 0)
                {
                    Console.WriteLine("\n=== GAME OVER ===");
                    Console.WriteLine("You have been defeated!");
                    break;
                }

                if (Player.CurrentRoom.Name == "Dragon's Treasury" && Player.CurrentRoom.CanExit())
                {
                    Console.WriteLine("\n=== VICTORY ===");
                    Console.WriteLine("You have conquered the dungeon and claimed the treasure!");
                    break;
                }

                Console.Write("\nWhat would you like to do? ");
                string input = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrEmpty(input))
                    continue;

                if (input == "quit" || input == "exit")
                {
                    isRunning = false;
                    Console.WriteLine("Thanks for playing!");
                    break;
                }

                ProcessCommand(input);
            }
        }

        private void ProcessCommand(string input)
        {
            var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var commandName = parts[0];
            var args = parts.Skip(1).ToArray();

            if (Commands.TryGetValue(commandName, out ICommand command))
            {
                try
                {
                    command.Execute(this, args);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error executing command: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Unknown command! Type 'help' for available commands.");
            }
        }

        public void ShowChallenges()
        {
            var incompleteChallenges = Player.CurrentRoom.Challenges
                .Where(c => !c.IsCompleted)
                .ToList();

            if (incompleteChallenges.Any())
            {
                Console.WriteLine("\nChallenges:");
                foreach (var challenge in incompleteChallenges)
                {
                    Console.WriteLine($"  - {challenge.Description}");
                }
            }
            else if (Player.CurrentRoom.Challenges.Any())
            {
                Console.WriteLine("\n✓ All challenges completed! You may leave this room.");
            }
        }

        public void ShowExits()
        {
            if (Player.CurrentRoom.Exits.Any())
            {
                var exitList = string.Join(", ", Player.CurrentRoom.Exits.Keys);
                Console.WriteLine($"\nExits: {exitList}");
            }
        }
    }
}