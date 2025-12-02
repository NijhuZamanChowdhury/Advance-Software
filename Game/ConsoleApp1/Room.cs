using System.Collections.Generic;
using System.Linq;

namespace Game
{
    public abstract class Room : IRoom
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }
        public List<IChallenge> Challenges { get; protected set; }
        public Dictionary<Direction, IRoom> Exits { get; protected set; }

        protected Room(string name, string description)
        {
            Name = name;
            Description = description;
            Challenges = new List<IChallenge>();
            Exits = new Dictionary<Direction, IRoom>();
        }
        
        public void DoExit(Direction direction, IRoom room)
        {
            Exits[direction] = room;
        }
        
        public bool IfExit()
        {
            return Challenges.All(c => c.IsCompleted);
        }
    }
}