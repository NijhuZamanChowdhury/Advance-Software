namespace Game
{
    public class UltimateRoom : Room
    {
        public UltimateRoom(string name, string description, IChallenge puzzle, IChallenge enemy) 
            : base(name, description)
        {
            Challenges.Add(puzzle);
            Challenges.Add(enemy);
        }
    }
}