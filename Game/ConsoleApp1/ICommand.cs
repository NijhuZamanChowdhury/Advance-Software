namespace Game
{
    public interface ICommand
    {
        string Name { get; }
        string Description { get; }
        void Execute(GameClass game, string[] args);
    }
}