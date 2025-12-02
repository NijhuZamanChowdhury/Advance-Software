namespace Game
{
    public class SkillRoom : Room
    {
        public SkillRoom(string name, string description, IChallenge puzzleChallenge) 
            : base(name, description)
        {
            Challenges.Add(puzzleChallenge);
        }
    }
}