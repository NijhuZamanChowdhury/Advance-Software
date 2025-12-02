namespace Game
{
    public class PhysicalRoom : Room
    {
        public PhysicalRoom(string name, string description, IChallenge enemyChallenge) 
            : base(name, description)
        {
            Challenges.Add(enemyChallenge);
        }
    }
}