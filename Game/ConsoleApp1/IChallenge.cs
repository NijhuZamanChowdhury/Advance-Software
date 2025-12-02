using System;

namespace Game
{
    public interface IChallenge
    {
        string Description { get; }
        bool IsCompleted { get; }
        Result Attempt(string input, IPlayer player);
    }
}