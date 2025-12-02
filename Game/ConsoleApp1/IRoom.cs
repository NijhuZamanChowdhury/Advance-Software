using System.Collections.Generic;

namespace Game
{
    public interface IRoom
    {
        string Name { get; }
        string Description { get; }
        List<IChallenge> Challenges { get; }
        Dictionary<Direction, IRoom> Exits { get; }
        bool IfExit();
        void DoExit(Direction direction, IRoom room);
    }
}