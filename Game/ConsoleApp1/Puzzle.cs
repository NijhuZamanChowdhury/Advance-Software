namespace Game
{
    public class Puzzle : IChallenge
    {
        public string Description { get; private set; }
        public bool IsCompleted { get; private set; }
        
        private int answer;
        private int attemptsLeft;
        private int maxAttempts;

        public Puzzle(string question, int answer, int maxAttempts = 4)
        {
            Description = $"Puzzle: {question} (Attempts: {maxAttempts})";
            this.answer = answer;
            this.maxAttempts = maxAttempts;
            this.attemptsLeft = maxAttempts;
        }
        
        public Result Attempt(string input, IPlayer player)
        {
            if (IsCompleted)
            {
                return new Result
                {
                    Success = true,
                    Message = "Already completed!"
                };
            }
            
            if (!int.TryParse(input, out int userAnswer))
            {
                return new Result
                {
                    Success = false,
                    Message = "Invalid number!"
                };
            }
            
            attemptsLeft--;
            
            if (userAnswer == answer)
            {
                IsCompleted = true;
                return new Result
                {
                    Success = true,
                    Message = "Correct! The puzzle is solved!"
                };
            }
            
            if (attemptsLeft > 0)
            {
                return new Result
                {
                    Success = false,
                    Message = $"Wrong answer! {attemptsLeft} attempts remaining."
                };
            }
            
            return new Result
            {
                Success = false,
                Message = "Out of attempts! You take 10 damage from the puzzle's magic.",
                Damage = 10
            };
        }
    }
}