namespace Game
{
    public class Result
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int Damage { get; set; }
        
        public Result()
        {
            Success = false;
            Message = string.Empty;
            Damage = 0;
        }
    }
}